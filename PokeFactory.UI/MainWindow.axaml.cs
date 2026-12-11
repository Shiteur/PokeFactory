using Avalonia.Controls;
using Avalonia.Input;
using System;
using System.ComponentModel.Design;
using System.Threading.Tasks;

namespace PokeFactory.UI;

public partial class MainWindow : Window
{
    private readonly MusicPlayer _music = new();
    private readonly XInputGamepad _gamepad;
    private IMenuView? _current;

    public MainWindow()
    {
        InitializeComponent();
        _gamepad = new XInputGamepad(() => IsActive);
        _gamepad.CommandReceived += command => _current?.OnCommand(command);
        ShowHome();
    }

    private void SetView(Control view)
    {
        Host.Content = view;
        _current = view as IMenuView;
    }

    private void ShowHome()
    {
        var home = new HomeView();
        home.DemoRequested += () => _ = RunDemoAsync();
        home.QuitRequested += Close;
        SetView(home);
        _music.Play("menu.mp3");
    }

    private async Task RunDemoAsync()
    {
        var battle = new BattleView();
        SetView(battle);
        _music.Play("battle.mp3");
        await battle.RunDemoAsync();     // rend la main quand le joueur clique « Retour à l'accueil »
        ShowHome();
    }

    // Flèches du clavier : mêmes commandes que la manette (Entrée et Espace
    // activent déjà le bouton sélectionné, c'est natif).
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        MenuCommand? command = e.Key switch
        {
            Key.Up => MenuCommand.Up,
            Key.Down => MenuCommand.Down,
            Key.Left => MenuCommand.Left,
            Key.Right => MenuCommand.Right,
            _ => null
        };
        if (command != null)
        {
            _current?.OnCommand(command.Value);
            e.Handled = true;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _gamepad.Dispose();
        _music.Dispose();
        base.OnClosed(e);
    }
}