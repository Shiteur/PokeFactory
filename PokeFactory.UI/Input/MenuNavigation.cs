using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace PokeFactory.UI;

internal enum MenuCommand { Up, Down, Left, Right, Confirm }

internal interface IMenuView
{
    void OnCommand(MenuCommand command);
}

internal class ButtonNavigator
{
    private readonly Func<List<Button>> _getButtons;
    private int _index;

    public ButtonNavigator(Func<List<Button>> getButtons) => _getButtons = getButtons;

    public void FocusFirst()
    {
        _index = 0;
        Button? first = _getButtons().FirstOrDefault(b => b.IsEnabled);
        if (first != null) Dispatcher.UIThread.Post(() => first.Focus(NavigationMethod.Directional));
    }

    public void Handle(MenuCommand command)
    {
        List<Button> buttons = _getButtons().Where(b => b.IsEnabled).ToList();
        if (buttons.Count == 0) return;

        int focused = buttons.FindIndex(b => b.IsFocused);   // si la souris a changé le focus
        if (focused >= 0) _index = focused;
        _index = Math.Clamp(_index, 0, buttons.Count - 1);

        switch (command)
        {
            case MenuCommand.Confirm:
                buttons[_index].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                return;
            case MenuCommand.Up:
            case MenuCommand.Left:
                _index = (_index - 1 + buttons.Count) % buttons.Count;
                break;
            default:
                _index = (_index + 1) % buttons.Count;
                break;
        }
        buttons[_index].Focus(NavigationMethod.Directional);
    }
}