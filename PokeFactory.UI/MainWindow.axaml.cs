using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using PokemonGame;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;


namespace PokeFactory.UI;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _log = new();

    public MainWindow()
    {
        InitializeComponent();
        LogList.ItemsSource = _log;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        Journal.Message += AddLog;
        await RunTestBattle();
    }
    protected override void OnClosed(EventArgs e)
    {
        Journal.Message -= AddLog;
        base.OnClosed(e);
    }

    private void AddLog(string text)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => AddLog(text));
            return;
        }
        _log.Add(text);
        LogList.SelectedIndex = _log.Count - 1;
    }

    internal void ShowState(Pokemon player, Pokemon enemy)
    {
        MyName.Text = $"{player.Nickname} Niv.{player.Level} : {player.Pv}/{player.MaxPv} PV";
        MyHp.Maximum = player.MaxPv;
        MyHp.Value = player.Pv;

        EnemyName.Text = $"{enemy.Nickname} Niv.{enemy.Level} : {enemy.Pv}/{enemy.MaxPv} PV";
        EnemyHp.Maximum = enemy.MaxPv;
        EnemyHp.Value = enemy.Pv;
    }

    internal Task<int> AskChoice(string prompt, IReadOnlyList<(string Label, bool Enabled)> options)
    {
        var tcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        PromptText.Text = prompt;
        ChoicePanel.Children.Clear();

        for (int i = 0; i < options.Count; i++)
        {
            int index = i; //copie locale
            var button = new Button { Content = options[i].Label, IsEnabled = options[i].Enabled, Margin = new Thickness(4) };
            button.Click += (_, _) => { ChoicePanel.Children.Clear(); tcs.TrySetResult(index); };
            ChoicePanel.Children.Add(button);
        }
        return tcs.Task;
    }

    private async Task RunTestBattle()
    {
        try
        {
            //Même code que dans PokeFactory.Console/Program.cs pour créer les pokémons et les équipes
            PokemonSet poke1 = PokemonSetDatabase.Get("Bulbasure Set Training");
            PokemonSet poke2 = PokemonSetDatabase.Get("Charmander Set Training");
            PokemonSet poke3 = PokemonSetDatabase.Get("Squirtle Set Training");

            PokemonSet poke4 = PokemonSetDatabase.Get("Pidgey Set Training");
            PokemonSet poke5 = PokemonSetDatabase.Get("Geodude Set Training");
            PokemonSet poke6 = PokemonSetDatabase.Get("Yanma Set Training");

            Team player = new Team(new[] { PokemonFactory.CreateFromSet(poke1), PokemonFactory.CreateFromSet(poke3), PokemonFactory.CreateFromSet(poke5) }, true);
            Team IA = new Team(new[] { PokemonFactory.CreateFromSet(poke2), PokemonFactory.CreateFromSet(poke4), PokemonFactory.CreateFromSet(poke6) }, true);

            UIPlayerController cPlayer = new UIPlayerController("PlayerTest1", player, this);
            AIController cAI = new AIController("AITest1", IA);

            Battle battle = new Battle(new BattleField(cPlayer, cAI));

            await battle.StartBattle();

            PromptText.Text = "Combat terminé";
        }
        catch(Exception ex)
        {
            AddLog("Erreur : " + ex.Message);
        }
        
    }

}