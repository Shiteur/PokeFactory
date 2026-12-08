using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using PokemonGame;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Platform;


namespace PokeFactory.UI;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _log = new();
    private readonly Queue<string> _pending = new();
    private bool _pumping;

    private readonly Dictionary<string, Bitmap?> _sprites = new();

    public MainWindow()
    {
        InitializeComponent();
        LogList.ItemsSource = _log;
    }

    private Bitmap? LoadSprite(string speciesName)
    {
        string key = speciesName.ToLowerInvariant();
        if (_sprites.TryGetValue(key, out Bitmap? cached)) return cached;

        Bitmap? bitmap = null;
        try
        {
            bitmap = new Bitmap(AssetLoader.Open(new Uri($"avares://PokeFactory.UI/Assets/Sprites/{key}.png")));
        }
        catch { /* pas d'image pour cette espèce : on n'affiche rien */ }

        _sprites[key] = bitmap;
        return bitmap;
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
        _pending.Enqueue(text);
        if (!_pumping) _ = PumpLog();
    }
    private async Task PumpLog()
    {
        _pumping = true;
        while (_pending.Count > 0)
        {
            _log.Add(_pending.Dequeue());
            LogList.SelectedIndex = _log.Count - 1;
            await Task.Delay(500);
        }
        _pumping = false;
    }

    internal async Task WaitLogAsync()
    {
        while (_pumping) await Task.Delay(50);
    }

    internal void ShowState(Team player, Team enemy)
    {
        Pokemon playerPoke = player.Active;
        Pokemon enemyPoke = enemy.Active;

        MyName.Text = $"{playerPoke.Nickname} Niv.{playerPoke.Level} : {playerPoke.Pv}/{playerPoke.MaxPv} PV";
        MyHp.Maximum = playerPoke.MaxPv;
        MyHp.Value = playerPoke.Pv;

        EnemyName.Text = $"{enemyPoke.Nickname} Niv.{enemyPoke.Level} : {enemyPoke.Pv}/{enemyPoke.MaxPv} PV";
        EnemyHp.Maximum = enemyPoke.MaxPv;
        EnemyHp.Value = enemyPoke.Pv;

        FillTeam(MyTeamPanel, player);
        FillTeam(EnemyTeamPanel, enemy);

        MySprite.Source = LoadSprite(playerPoke.Species.Name);
        EnemySprite.Source = LoadSprite(enemyPoke.Species.Name);
    }
    private static void FillTeam(Panel panel, Team team)
    {
        panel.Children.Clear();
        foreach (Pokemon p in team.Pokemons)
        {
            panel.Children.Add(new Ellipse
            {
                Width = 14,
                Height = 14,
                Margin = new Thickness(2),
                Fill = p.Pv > 0 ? Brushes.LimeGreen : Brushes.DimGray,
                Stroke = p == team.Active ? Brushes.White : null,
                StrokeThickness = 2
            });
        }
    }

    internal async Task<int> AskChoice(string prompt, IReadOnlyList<(string Label, bool Enabled)> options)
    {
        await WaitLogAsync();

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
        return await tcs.Task;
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