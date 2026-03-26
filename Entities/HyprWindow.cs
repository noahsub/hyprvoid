////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// HyprWindow.cs
// Represents a minimized window and stores metadata for restoration and display.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace hyprvoid.Entities;

public class HyprWindow(string address, string title, string thumbnail)
{
    // The identifier for the window
    public readonly string Address = address;

    // The title of the window
    public readonly string Title = title;

    // The path to the thumbnail obtained for the window
    public readonly string Thumbnail = thumbnail;
}
