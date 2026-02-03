using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.MoveModule;
class StatChangeEffect : IMoveEffect
{
    private readonly List<StatStageChange> changes;
    private readonly bool affectUser;

    public StatChangeEffect(List<StatStageChange> changes, bool affectUser)
    {
        this.changes = changes;
        this.affectUser = affectUser;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        var realTargets = affectUser ? new[] { user } : targets;
        foreach (var target in realTargets)
        {
            target.BattleStats.ChangeStages(changes);
        }
    }
} 