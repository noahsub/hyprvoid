////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// HyprWindowManager.cs
// Manages window operations such as retrieving metadata, minimizing, and restoring windows.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using hyprvoid.Entities;
using Newtonsoft.Json.Linq;

namespace hyprvoid.Managers;

public static class HyprWindowManager
{
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// CURRENT (ACTIVE) WINDOW
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    // Get the address of the current window.
    public static string GetWindowAddress()
    {
        // Get the information of the currently active window
        var output = ProcessManager.RunCommand("hyprctl", ["activewindow", "-j"], true);

        // If there is no output simply return empty string
        if (output == "")
        {
            return "";
        }

        // Read the output in JSON format
        var activeWindow = JObject.Parse(output);
        // Get the address
        var address = activeWindow["address"];

        // If the address does not exist return the empty string
        if (address is null)
        {
            return "";
        }

        // Check if the address starts with 0x, if so return it, otherwise prefix the address with 0x and return it
        var addressStr = address.ToString();
        if (addressStr.StartsWith("0x"))
        {
            return addressStr;
        }

        return "0x" + address;
    }

    // Get the class + title of the current window.
    public static string GetWindowTitle()
    {
        // Get the information of the currently active window
        var output = ProcessManager.RunCommand("hyprctl", ["activewindow", "-j"], true);

        // If there is no output simply return empty string
        if (output == "")
        {
            return "";
        }

        // Read the output in JSON format
        var activeWindow = JObject.Parse(output);
        // Get the title
        var title = activeWindow["title"];
        var program = activeWindow["class"];

        // Return the title as a string or simply the empty string if it does not exist
        return $"{program?.ToString() ?? ""} - {title?.ToString() ?? ""}";
    }

    // Take a screenshot of the current window (hyprshot implementation).
    // [Obsolete(
    //     "Use GetWindowThumbnail instead. Uses grim instead of hyprshot because it is much faster."
    // )]
    // public static string GetWindowThumbnailHyprshot(string windowAddress)
    // {
    //     // Get the path to the OS' temporary directory
    //     var tempPath = System.IO.Path.GetTempPath();
    //
    //     // Create the path to the window thumbnail based on its address
    //     var thumbnailFileName = $"{windowAddress}.png";
    //     var thumbnailFilePath = System.IO.Path.Combine(tempPath, thumbnailFileName);
    //
    //     // Capture the thumbnail using hyprshot
    //     ProcessManager.RunCommand(
    //         "hyprshot",
    //         ["-m", "window", "-m", "active", "-s", "-o", tempPath, "-f", thumbnailFileName]
    //     );
    //
    //     return thumbnailFilePath;
    // }

    // Take a screenshot of the current window (grim implementation)
    public static string GetWindowThumbnail(string windowAddress)
    {
        // Get the path to the OS' temporary directory
        var tempPath = System.IO.Path.GetTempPath();

        // Create the path to the window thumbnail based on its address
        var thumbnailFilePath = System.IO.Path.Combine(tempPath, $"{windowAddress}.png");
        
        // If the image does not exist simply return empty string
        if (!File.Exists(thumbnailFilePath))
        {
            return "";
        }

        // Get active windows from Hyprland
        var output = ProcessManager.RunCommand("hyprctl", ["clients", "-j"], true);

        // If there is no output simply return empty string
        if (output == "")
        {
            return "";
        }

        // Get information about all windows
        var clients = string.IsNullOrWhiteSpace(output) ? new JArray() : JArray.Parse(output);

        // Find target window
        var window = clients
            .OfType<JObject>()
            .FirstOrDefault(window => (string?)window["address"] == windowAddress);

        // Determine geometry of window to pass into grim
        var position = (JArray?)window?["at"];
        var size = (JArray?)window?["size"];
        var geometry = $"{position![0]},{position![1]} {size![0]}x{size![1]}";

        // Capture the thumbnail using grim
        ProcessManager.RunCommand("grim", ["-g", geometry, thumbnailFilePath]);

        return thumbnailFilePath;
    }

    // Minimize the current window by sending it to the hyprvoid workspace.
    public static void Minimize(HyprWindow window)
    {
        var address = window.Address;
        ProcessManager.RunCommand(
            "hyprctl",
            ["dispatch", "movetoworkspacesilent", $"special:hyprvoid,address:{address}"]
        );
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// MINIMIZED WINDOWS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    // Bring a window from the hyprvoid workspace to the current workspace.
    public static void Restore(HyprWindow window)
    {
        var address = window.Address;
        ProcessManager.RunCommand(
            "hyprctl",
            ["dispatch", "movetoworkspace", $"+0,address:{address}"]
        );
    }

    // List the windows that have been minimized to the hyprvoid workspace.
    public static List<HyprWindow> GetVoidWindows()
    {
        var windows = new List<HyprWindow>();

        var output = ProcessManager.RunCommand("hyprctl", ["clients", "-j"], true);
        var clients = JArray.Parse(output);

        foreach (JToken client in clients)
        {
            // Get the workspace name, if it doesn't exist set it to the empty string
            var workspaceName = client["workspace"]?["name"]?.ToString() ?? "";

            // If not the hyprvoid workspace continue
            if (workspaceName is "" or not "special:hyprvoid")
            {
                continue;
            }

            // Get the address and title, if they don't exist set them to the empty string
            var address = client["address"]?.ToString() ?? "";
            var title =
                $"{client["class"]?.ToString() ?? ""} - {client["title"]?.ToString() ?? ""}";

            // If invalid address continue
            if (address == "")
            {
                continue;
            }

            // Get the thumbnail path
            var tempPath = System.IO.Path.GetTempPath();
            var thumbnailFileName = $"{address}.png";
            var thumbnailFilePath = System.IO.Path.Combine(tempPath, thumbnailFileName);

            // Create a HyprWindow object and add it to the list of windows
            windows.Add(new HyprWindow(address, title, thumbnailFilePath));
        }

        return windows;
    }
}
