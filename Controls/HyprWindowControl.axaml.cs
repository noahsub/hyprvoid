using System.Diagnostics.CodeAnalysis;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using HyprVoid.Entities;
using HyprVoid.Managers;

namespace HyprVoid.Controls;

public partial class HyprWindowControl : UserControl
{
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// HYPRWINDOW CLASS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    
    public required HyprWindow HyprWindow;
    
    [SetsRequiredMembers]
    public HyprWindowControl(HyprWindow window)
    {
        // Initialize the control's elements using the window's title and thumbnail 
        HyprWindow = window;
        InitializeComponent();
        Title.Text = window.Title;
        // Open the image as a stream and decode it to a lower width to reduce memory usage
        using var stream = File.OpenRead(window.Thumbnail);
        var thumbnailBitmap = Bitmap.DecodeToWidth(stream, 100);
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
        BackgroundRectangle.Fill = new SolidColorBrush(isSelected ? Colors.SlateGray : Color.FromArgb(255, 36, 37, 43));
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
        var selectedColour = Colors.SlateGray;
        BackgroundRectangle.Fill = new SolidColorBrush(selectedColour);
    }

    // Remove highlight from the control if the pointer exits it.
    private void InputElement_OnPointerExited(object? sender, PointerEventArgs e)
    {
        var originalColour = Color.FromArgb(255, 36, 37, 43);
        BackgroundRectangle.Fill = new SolidColorBrush(originalColour);
    }
}