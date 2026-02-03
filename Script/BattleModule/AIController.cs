using PokemonGame.CoreModule;
using PokemonGame.DataModule;

namespace PokemonGame.BattleModule;

class AIController : IBattleController
{
    private static readonly Random random = new();
    private Team _team;
    public AIController(Team team)
    {
        _team= team;
    }

    public BattleAction ChooseAction(BattleField field)
    {
        return new AttackAction(_team.Active, MoveDatabase.Get("Struggle"));
    }

    public Pokemon ChooseSwitch(Team team, Pokemon current)
    {
        var pokemons = team._pokemons.Where(p => p.Pv > 0 && p != current).ToList();
        return pokemons[random.Next(pokemons.Count)];
    }
}