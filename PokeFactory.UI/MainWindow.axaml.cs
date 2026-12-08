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
using System.Linq;


namespace PokeFactory.UI;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _log = new();
    private readonly Queue<(Action Apply, int DelayMs)> _pending = new();
    private bool _pumping;

    private readonly Dictionary<string, Bitmap?> _sprites = new();

    private record PokeView(string Species, string Nickname, int Level, int Pv, int MaxPv);
    private record TeamView(PokeView Active, List<(bool Alive, bool IsActive)> Members);

    private Team? _playerTeam;
    private Team? _enemyTeam;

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
        BattleEvents.StateChanged += OnStateChanged;
        await RunTestBattle();
    }
    protected override void OnClosed(EventArgs e)
    {
        Journal.Message -= AddLog;
        BattleEvents.StateChanged -= OnStateChanged;
        base.OnClosed(e);
    }

    private void Enqueue(Action apply, int delayMs)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => Enqueue(apply, delayMs));
            return;
        }
        _pending.Enqueue((apply, delayMs));
        if (!_pumping) _ = PumpLog();
    }
    private void AddLog(string text) => Enqueue(() =>
    {
        _log.Add(text);
        LogList.SelectedIndex = _log.Count - 1;
    }, 500);
    private async Task PumpLog()
    {
        _pumping = true;
        while (_pending.Count > 0)
        {
            var (apply, delay) = _pending.Dequeue();
            apply();
            await Task.Delay(delay);
        }
        _pumping = false;
    }

    internal async Task WaitLogAsync()
    {
        while (_pumping) await Task.Delay(50);
    }

    private static TeamView Capture(Team team)
    {
        Pokemon a = team.Active;
        return new TeamView(
            new PokeView(a.Species.Name, a.Nickname, a.Level, a.Pv, a.MaxPv),
            team.Pokemons.Select(p => (Alive: p.Pv > 0, IsActive: p == team.Active)).ToList());
    }
    private void OnStateChanged()
    {
        if (_playerTeam == null || _enemyTeam == null) return;

        TeamView mine = Capture(_playerTeam);      // photo prise MAINTENANT, avant que le moteur continue
        TeamView enemy = Capture(_enemyTeam);
        Enqueue(() =>
        {
            ShowPokemon(mine, MyName, MyHp, MySprite, MyTeamPanel);
            ShowPokemon(enemy, EnemyName, EnemyHp, EnemySprite, EnemyTeamPanel);
        }, 400);
    }
    private void ShowPokemon(TeamView view, TextBlock name, ProgressBar hp, Image sprite, Panel teamPanel)
    {
        PokeView p = view.Active;
        name.Text = $"{p.Nickname} Niv.{p.Level} : {p.Pv}/{p.MaxPv} PV";
        hp.Maximum = p.MaxPv;
        hp.Value = p.Pv;

        double ratio = (double)p.Pv / p.MaxPv;
        hp.Foreground = ratio > 0.5 ? Brushes.LimeGreen : ratio > 0.2 ? Brushes.Orange : Brushes.Red;

        sprite.Source = LoadSprite(p.Species);
        FillTeam(teamPanel, view.Members);
    }

    private static void FillTeam(Panel panel, List<(bool Alive, bool IsActive)> members)
    {
        panel.Children.Clear();
        foreach (var m in members)
        {
            panel.Children.Add(new Ellipse
            {
                Width = 14,
                Height = 14,
                Margin = new Thickness(2),
                Fill = m.Alive ? Brushes.LimeGreen : Brushes.DimGray,
                Stroke = m.IsActive ? Brushes.White : null,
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


            _playerTeam = player;
            _enemyTeam = IA;
            OnStateChanged();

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