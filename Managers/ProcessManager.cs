////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// ProcessManager.cs
// Manages process execution and process output capture.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace HyprVoid.Managers;

public static class ProcessManager
{
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// RUNNING COMMANDS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    
    // Runs a program with a given list of arguments with the option to return its output.
    public static string RunCommand(string program, List<string> arguments, bool output=false)
    {
        // No reason program should be invoking programs outside from this established set
        var allowedPrograms = new HashSet<string>() { "hyprctl", "hyprshot", "grim" };
        if (!allowedPrograms.Contains(program))
        {
            return "";
        }
        
        // Create process
        var process = new Process();
        process.StartInfo.FileName = program;
        // Direct execution without shell and suppress console/UI window from spawning
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.CreateNoWindow = true;
        // Determine if the output of the program should be captured
        process.StartInfo.RedirectStandardOutput = output;

        // Add each argument provided in the list of arguments to the process' argument list
        foreach (var argument in arguments)
        {
            process.StartInfo.ArgumentList.Add(argument);
        }

        // Attempt to run the process with the provided arguments
        try
        {
            process.Start();
        }
        catch (Exception)
        {
            return "";
        }

        // If the invoked program hangs, or is simply running for too long, terminate it
        if (!process.WaitForExit(2000))
        {
            process.Kill();
            return "";
        }

        // If output is true return the captured output of the program, otherwise empty string
        return output ? process.StandardOutput.ReadToEnd() : "";
    }
}