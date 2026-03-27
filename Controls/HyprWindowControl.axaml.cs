////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// HyprWindowControl.axaml.cs
// Visually represents minimized windows and handles restoring them.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System.Diagnostics.CodeAnalysis;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using hyprvoid.Entities;
using hyprvoid.Managers;

namespace hyprvoid.Controls;

public partial class HyprWindowControl : UserControl
{
    public required HyprWindow HyprWindow;

    [SetsRequiredMembers]
    public HyprWindowControl(HyprWindow window)
    {
        // Initialize the control's elements using the window's title and thumbnail
        HyprWindow = window;
        InitializeComponent();
        Title.Text = window.Title;

        // Ensure the thumbnail file exists before trying to load it
        if (!File.Exists(window.Thumbnail))
        {
            return;
        }
        
        // Open the image as a stream and decode it to a lower width to reduce memory usage
        using var stream = File.OpenRead(window.Thumbnail);
        var imageSize = Avalonia.Application.Current?.Resources["Image.Size"] as double? ?? 200;
        var thumbnailBitmap = Bitmap.DecodeToWidth(stream, (int)imageSize);
        Thumbnail.Source = thumbnailBitmap;
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// SELECTION
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    // Restore the selected window.
    public void Select()
    {
        // Bring the selected window from the hyprvoid workspace to the current workspace
        HyprWindowManager.Restore(HyprWindow);

        // Remove the associated control from the parent stack panel
        if (Parent is StackPanel parentPanel)
        {
            parentPanel.Children.Remove(this);

            // Close the window
            if (TopLevel.GetTopLevel(parentPanel) is Window window)
            {
                window.Close();
            }
        }
    }

    // Set the background colour of the control to indicate if it is selected or not.
    public void SetSelected(bool isSelected)
    {
        // Set background colour based on selection
        var selectedBackground = (IBrush?)
            Avalonia.Application.Current?.Resources["Item.SelectedBackground"];
        var unselectedBackground = (IBrush?)
            Avalonia.Application.Current?.Resources["Item.Background"];

        // Fill background with fallback values
        BackgroundRectangle.Fill = isSelected
            ? selectedBackground ?? Brushes.SlateGray
            : unselectedBackground ?? Brushes.Black;
        
        // Set foreground colour based on selection
        var selectedForeground = (IBrush?)
            Avalonia.Application.Current?.Resources["Item.SelectedForeground"];
        var unselectedForeground = (IBrush?)
            Avalonia.Application.Current?.Resources["Item.Foreground"];
        
        Title.Foreground = isSelected
            ? selectedForeground ?? Brushes.White
            : unselectedForeground ?? Brushes.White;
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// EVENTS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    // When the control is clicked restore the associated window from the hyprvoid workspace.
    private void InputElement_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        Select();
    }

    // Highlight the control if the pointer enters it.
    private void InputElement_OnPointerEntered(object? sender, PointerEventArgs e)
    {
        SetSelected(true);
    }

    // Remove highlight from the control if the pointer exits it.
    private void InputElement_OnPointerExited(object? sender, PointerEventArgs e)
    {
        SetSelected(false);
    }
}
