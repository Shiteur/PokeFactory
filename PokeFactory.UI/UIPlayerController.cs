using PokemonGame;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using System.Linq;
using System.Threading.Tasks;

namespace PokeFactory.UI;

class UIPlayerController : IBattleController
{
    private readonly MainWindow _window;

    public string Name { get; }
    public Team Team { get; }

    public UIPlayerController(string name, Team team, MainWindow window)
    {
        Name = name;
        Team = team;
        _window = window;
    }

    public async Task<BattleAction> ChooseAction(BattleField field)
    {
        while (true)
        {
            Pokemon enemy = field.GetOpponent(Team.Active).First();
            await _window.WaitLogAsync();
            _window.ShowState(Team, field.GetTeamOf(enemy));

            bool canSwitch = Team.Pokemons.Any(p => p != Team.Active && p.Pv > 0);
            int choice = await _window.AskChoice("Que faire?", new[] { ("Attaquer", true), ("Changer de Pokémon", canSwitch)});

            BattleAction? action = choice == 0 ? await ChooseAttack(Team.Active) : await ChooseSwitchAction();

            if (action != null) return action;

        }
    }

    private async Task<BattleAction?> ChooseAttack(Pokemon pokemon)
    {
        if (!pokemon.HasAnyMoveWithPP())
        {
            Journal.Log($"{pokemon.Nickname} n'a plus de PP!");
            Journal.Log($"{pokemon.Nickname} est forcé d'utiliser Lutte!");
            return new AttackAction(pokemon, MoveDatabase.Get("Struggle"));

        }

        var options = pokemon.Moves.Select(m => ($"{m.Name} ({m.Type.First()}) PP {m.PP}/{m.MaxPP}", m.HasPP)).Append(("Retour", true)).ToList();

        int choice = await _window.AskChoice($"Capacité de {pokemon.Nickname}", options);
        if (choice >= pokemon.Moves.Count) return null; // Retour

        var move = pokemon.Moves[choice];
        bool moveOk = true;
        pokemon.HeldItem?.OnBeforeMove(pokemon, move, ref moveOk);
        if (!moveOk)
        {
            Journal.Log("Mauvaise sélection de capacité!");
            return null;
        }
        pokemon.SelectMove = move;
        return new AttackAction(pokemon, move);
    }
    private async Task<BattleAction?> ChooseSwitchAction()
    {
        var options = Team.Pokemons.Select(p => ($"{p.Nickname} Niv.{p.Level} {p.Pv}/{p.MaxPv}", p != Team.Active && p.Pv > 0)).Append(("Retour", true)).ToList();

        int choice = await _window.AskChoice("Choisis le nouveau Pokémon", options);
        if (choice >= Team.Pokemons.Count) return null; //Retour

        return new SwitchAction(Team.Active, Team, Team.Pokemons[choice]);

    }
    public async Task<Pokemon> ChooseSwitch(Team team, Pokemon current)
    {
        var options = team.Pokemons.Select(p => ($"{p.Nickname} Niv.{p.Level} {p.Pv}/{p.MaxPv}", p != current && p.Pv > 0)).ToList();

        int choice = await _window.AskChoice("Choisis un Pokémon pour changer", options);
        return team.Pokemons[choice];
    }
}
