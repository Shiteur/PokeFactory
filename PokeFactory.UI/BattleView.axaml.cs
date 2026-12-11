using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using PokemonGame;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using PokemonGame.StatsModule;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;


namespace PokeFactory.UI;

public partial class BattleView : UserControl, IMenuView
{
    private readonly ObservableCollection<string> _log = new();
    private readonly Queue<(Func<Task> Apply, int DelayMs)> _pending = new();
    private readonly ButtonNavigator _nav;
    private bool _pumping;

    private readonly Dictionary<string, Bitmap?> _sprites = new();

    private record PokeView(Pokemon Who, string Species, string Nickname, int Level, int Pv, int MaxPv, string? Status, List<(string Label, int Stage)> Stages);
    private record TeamView(PokeView Active, List<(bool Alive, bool IsActive, string? Status)> Members);
    private record FieldView(string? Weather, string? Terrain);

    private Team? _playerTeam;
    private Team? _enemyTeam;
    private readonly Side _mine;
    private readonly Side _enemy;
    private BattleField? _field;

    public BattleView()
    {
        InitializeComponent();
        _nav = new ButtonNavigator(() => ChoicePanel.Children.OfType<Button>().ToList());
        _mine = new Side(MyName, MyHp, MySprite, MyTeamPanel, MyStatus, MyStats);
        _enemy = new Side(EnemyName, EnemyHp, EnemySprite, EnemyTeamPanel, EnemyStatus, EnemyStats);
        LogList.ItemsSource = _log;
    }

    void IMenuView.OnCommand(MenuCommand command) => _nav.Handle(command);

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

    private void Enqueue(Func<Task> apply, int delayMs)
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
        return Task.CompletedTask;
    }, 500);
    private async Task PumpLog()
    {
        _pumping = true;
        while (_pending.Count > 0)
        {
            var (apply, delay) = _pending.Dequeue();
            try { await apply(); }
            catch (Exception ex) { _log.Add("Erreur d'affichage : " + ex.Message); }
            await Task.Delay(delay);
        }
        _pumping = false;
    }

    private sealed record Side(TextBlock Name, ProgressBar Hp, Image Sprite, Panel TeamPanel, Border Status, Panel Stats)
    {
        public PokeView? Shown { get; set; }
    }
    private static readonly Dictionary<string, (string Label, IBrush Color)> StatusStyles = new()
    {
        ["Burn"] = ("BRU", Brushes.OrangeRed),
        ["Paralysis"] = ("PAR", Brushes.Goldenrod),
        ["Sleep"] = ("SOM", Brushes.SlateGray),
        ["Freeze"] = ("GEL", Brushes.DodgerBlue),
        ["Poison"] = ("PSN", Brushes.DarkOrchid),
        ["Badly Poisoned"] = ("TOX", Brushes.Purple),
        ["KO"] = ("KO", Brushes.DimGray),
    };
    private static readonly Dictionary<string, (string Label, IBrush Color)> FieldStyles = new()
    {
        ["Rain"] = ("Pluie", Brushes.RoyalBlue),
        ["Harsh Sunlight"] = ("Soleil", Brushes.DarkOrange),
        ["Sandstorm"] = ("Tempête de sable", Brushes.Peru),
        ["Hail"] = ("Grêle", Brushes.CadetBlue),
        ["Snow"] = ("Neige", Brushes.DeepSkyBlue),
        ["Electric Terrain"] = ("Champ Électrifié", Brushes.Goldenrod),
        ["Grassy Terrain"] = ("Champ Herbu", Brushes.SeaGreen),
        ["Misty Terrain"] = ("Champ Brumeux", Brushes.PaleVioletRed),
        ["Psychic Terrain"] = ("Champ Psychique", Brushes.MediumPurple),
    };
    private static string StatLabel(BattleStatsType stat) => stat switch
    {
        BattleStatsType.Attack => "ATQ",
        BattleStatsType.Defense => "DÉF",
        BattleStatsType.SpeAttack => "ATQ SPÉ",
        BattleStatsType.SpeDefense => "DÉF SPÉ",
        BattleStatsType.Speed => "VIT",
        BattleStatsType.Accuracy => "PRÉ",
        BattleStatsType.Evasion => "ESQ",
        _ => stat.ToString()
    };

    internal async Task WaitLogAsync()
    {
        while (_pumping) await Task.Delay(50);
    }

    private static TeamView Capture(Team team)
    {
        Pokemon a = team.Active;
        return new TeamView(
            new PokeView(a, a.Species.Name, a.Nickname, a.Level, a.Pv, a.MaxPv,
             a.Pv <= 0 ? "KO" : a.CurrentStatus?.Name,
             Enum.GetValues<BattleStatsType>().Select(s => (Label: StatLabel(s), Stage: a.BattleStats.GetStage(s))).Where(x => x.Stage != 0).ToList()),
            team.Pokemons.Select(p => (Alive: p.Pv > 0, IsActive: p == team.Active, Status: p.CurrentStatus?.Name)).ToList());
    }
    private void OnStateChanged()
    {
        if (_playerTeam == null || _enemyTeam == null) return;

        TeamView mine = Capture(_playerTeam);      
        TeamView enemy = Capture(_enemyTeam);
        FieldView field = new(_field?.CurrentWeather?.Name, _field?.CurrentTerrain?.Name);

        Enqueue(() => { 
            ShowField(field); 
            return Task.WhenAll(ApplyAsync(_mine, mine), ApplyAsync(_enemy, enemy));
        }, 250);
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
    private async Task ApplyAsync(Side side, TeamView view)
    {
        PokeView? before = side.Shown;
        PokeView now = view.Active;

        // Même Pokémon qu'avant mais PV différents : on anime la barre (dégâts ou soin)
        if (before != null && before.Who == now.Who && before.Pv != now.Pv)
            await AnimateHp(side, before, now);

        Refresh(side, view);          // état final : sprite, statut, pastilles
        side.Shown = now;
    }
    private async Task AnimateHp(Side side, PokeView from, PokeView to)
    {
        // Plus la variation est grosse (en % des PV max), plus l'animation dure
        int duration = (int)Math.Clamp(Math.Abs(to.Pv - from.Pv) / (double)to.MaxPv * 1500, 300, 1500);

        var clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < duration)
        {
            double t = (double)clock.ElapsedMilliseconds / duration;
            SetHp(side, from.Pv + (to.Pv - from.Pv) * t, to);
            await Task.Delay(16);                      // environ 60 images par seconde
        }
        SetHp(side, to.Pv, to);
    }
    private void SetHp(Side side, double hp, PokeView p)
    {
        side.Hp.Maximum = p.MaxPv;
        side.Hp.Value = hp;
        side.Name.Text = $"{p.Nickname} Niv.{p.Level} : {(int)Math.Ceiling(hp)}/{p.MaxPv} PV";

        double ratio = hp / p.MaxPv;
        side.Hp.Foreground = ratio > 0.5 ? Brushes.LimeGreen : ratio > 0.2 ? Brushes.Orange : Brushes.Red;
    }
    private void Refresh(Side side, TeamView view)
    {
        PokeView p = view.Active;
        SetHp(side, p.Pv, p);
        side.Sprite.Source = LoadSprite(p.Species);
        ShowStatus(side.Status, p.Status);
        FillTeam(side.TeamPanel, view.Members);
        ShowStages(side.Stats, p.Stages);
    }
    private static void ShowStatus(Border badge, string? status)
    {
        if (status != null && StatusStyles.TryGetValue(status, out var style))
        {
            badge.Background = style.Color;
            badge.Child = new TextBlock { Text = style.Label, Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeight.Bold };
            badge.IsVisible = true;
        }
        else
        {
            badge.IsVisible = false;
        }
    }
    private static void ShowStages(Panel panel, List<(string Label, int Stage)> stages)
    {
        panel.Children.Clear();
        foreach (var (label, stage) in stages)
        {
            panel.Children.Add(new Border
            {
                Background = stage > 0 ? Brushes.ForestGreen : Brushes.Firebrick,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(6, 1),
                Margin = new Thickness(0, 2, 4, 0),
                Child = new TextBlock { Text = $"{label} {(stage > 0 ? "+" : "")}{stage}", Foreground = Brushes.White, FontSize = 12 }
            });
        }
    }
    private static void FillTeam(Panel panel, List<(bool Alive, bool IsActive, string? Status)> members)
    {
        panel.Children.Clear();
        foreach (var m in members)
        {
            IBrush fill = !m.Alive ? Brushes.DimGray
                : m.Status != null && StatusStyles.TryGetValue(m.Status, out var s) ? s.Color
                : Brushes.IndianRed;

            panel.Children.Add(new Ellipse
            {
                Width = 14,
                Height = 14,
                Margin = new Thickness(2),
                Fill = fill,
                Stroke = m.IsActive ? Brushes.White : null,
                StrokeThickness = 2
            });
        }
    }
    private void ShowField(FieldView field)
    {
        FieldPanel.Children.Clear();
        foreach (string? name in new[] { field.Weather, field.Terrain })
        {
            if (name == null) continue;

            string label = name;
            IBrush color = Brushes.Gray;
            if (FieldStyles.TryGetValue(name, out var style)) { label = style.Label; color = style.Color; }

            FieldPanel.Children.Add(new Border
            {
                Background = color,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(8, 2),
                Margin = new Thickness(0, 0, 6, 0),
                Child = new TextBlock { Text = label, Foreground = Brushes.White, FontWeight = FontWeight.Bold }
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

    public async Task RunDemoAsync()
    {
        // On écoute le moteur seulement pendant CE combat
        Journal.Message += AddLog;
        BattleEvents.StateChanged += OnStateChanged;
        try
        {
            await RunTestBattle();
            await AskChoice("Combat terminé", new[] { ("Retour à l'accueil", true) });
        }
        finally
        {
            Journal.Message -= AddLog;
            BattleEvents.StateChanged -= OnStateChanged;
        }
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

            PokemonSet poke7 = PokemonSetDatabase.Get("Hippopotas Set Training");
            PokemonSet poke8 = PokemonSetDatabase.Get("Grookey Set Training");

            Team player = new Team(new[] { PokemonFactory.CreateFromSet(poke8), PokemonFactory.CreateFromSet(poke3), PokemonFactory.CreateFromSet(poke5), PokemonFactory.CreateFromSet(poke7) }, true);
            Team IA = new Team(new[] { PokemonFactory.CreateFromSet(poke1), PokemonFactory.CreateFromSet(poke2), PokemonFactory.CreateFromSet(poke4), PokemonFactory.CreateFromSet(poke6) }, true);

            UIPlayerController cPlayer = new UIPlayerController("PlayerTest1", player, this);
            AIController cAI = new AIController("AITest1", IA);


            _playerTeam = player;
            _enemyTeam = IA;
            _field = new BattleField(cPlayer, cAI);
            Battle battle = new Battle(_field);
            OnStateChanged();

            await battle.StartBattle();
        }
        catch(Exception ex)
        {
            AddLog("Erreur : " + ex.Message);
        }
        
    }

}