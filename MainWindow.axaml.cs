////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// MainWindow.xaml.cs
// Main window of the application responsible for restoring windows stored in the hyprvoid workspace.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using HyprVoid.Controls;
using HyprVoid.Entities;

namespace HyprVoid;

public partial class MainWindow : Window
{
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// MAIN WINDOW CLASS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    
    private int _selectedIndex;
    
    public MainWindow(List<HyprWindow> windows)
    {
        InitializeComponent();
     
        // Get the information about the windows in the hyprvoid workspace and add them to the VoidWindowStackPanel
        foreach (var window in windows)
        {
            VoidWindowStackPanel.Children.Add(new HyprWindowControl(window));
        }

        // If there are no windows in the hyprvoid workspace, close the main window.
        if (windows.Count == 0)
        {
            Close();
        }

        // Set the default selected index to 0
        _selectedIndex = 0;
        SetItemSelection(_selectedIndex, true);
        
        Focus();
    }
    
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// HELPERS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    
    // Moves the selection by the given delta, wrapping around the list.
    private void Move(int delta)
    {
        SetItemSelection(_selectedIndex, false);
        var numWindows = VoidWindowStackPanel.Children.Count;
        // Compute the new selected index and wraps if required
        _selectedIndex = (_selectedIndex + delta + numWindows) % numWindows;
        SetItemSelection(_selectedIndex, true);
        // Scroll to the selected item in the VoidWindowStackPanel
        VoidWindowStackPanel.Children[_selectedIndex].BringIntoView();
    }

    // Set an item in the VoidWindowStackPanel to appear selected or unselected.
    private void SetItemSelection(int index, bool isSelected)
    {
        // Assume that all items within the VoidWindowStackPanel are of type HyprWindowControl
        
        // Check that the index is valid
        if (index < 0 || index >= VoidWindowStackPanel.Children.Count)
        {
            return;
        }
        
        // Set the item to selected or unselected
        (VoidWindowStackPanel.Children[index] as HyprWindowControl)?.SetSelected(isSelected);        
    }
    
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// EVENTS
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    
    // Handles keyboard input to navigate and select items, or close the window.
    private void MainWindow_OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            // Esc => Close window
            case Key.Escape:
                Close();
                break;
            // Up => Move selection up
            case Key.Up:
                Move(-1);
                break;
            // Down => Move selection down
            case Key.Down:
                Move(1);
                break;
            // Tab => Move selection down
            case Key.Tab:
                Move(1);
                e.Handled = true;
                break;
            // Enter => Bring window back to current workspace
            case Key.Enter:
                (VoidWindowStackPanel.Children[_selectedIndex] as HyprWindowControl)?.Select();
                break;
        }
    }

    private void VoidWindowStackPanel_OnPointerMoved(object? sender, PointerEventArgs e)
    {
        // Get the position of the mouse in relation to the VoidWindowStackPanel
        var position = e.GetPosition(VoidWindowStackPanel);
        
        var numControls = VoidWindowStackPanel.Children.Count;
        for (var i = 0; i < numControls; i++)
        {
            // Determine which item is being hovered over by the mouse
            var control = VoidWindowStackPanel.Children[i];
            
            // If the item is not the one the mouse is hovering over, skip to the next item
            if (!control.Bounds.Contains(position))
            {
                continue;
            }
            
            // If the item is already selected end search
            if (i == _selectedIndex)
            {
                return;
            }
                
            // Deselect current item and select the one the mouse is hovering over
            SetItemSelection(_selectedIndex, false);
            _selectedIndex = i;
            SetItemSelection(_selectedIndex, true);
            return;
        }
    }
}