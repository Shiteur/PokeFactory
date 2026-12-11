using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace PokeFactory.UI;

public partial class HomeView : UserControl, IMenuView
{
    public event Action? DemoRequested;
    public event Action? QuitRequested;
    private readonly ButtonNavigator _nav;

    public HomeView()
    {
        InitializeComponent();
        _nav = new ButtonNavigator(() => new List<Button> { DemoButton, QuitButton });
        AttachedToVisualTree += (_, _) => _nav.FocusFirst();
    }

    private void OnDemoClick(object? sender, RoutedEventArgs e) => DemoRequested?.Invoke();
    private void OnQuitClick(object? sender, RoutedEventArgs e) => QuitRequested?.Invoke();

    void IMenuView.OnCommand(MenuCommand command) => _nav.Handle(command);
}