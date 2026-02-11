using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.MoveModule;
class StatChangeEffect : IMoveEffect
{
    public readonly List<StatStageChange> changes;
    public readonly bool affectUser;

    public StatChangeEffect(List<StatStageChange> changes, bool affectUser)
    {
        this.changes = changes;
        this.affectUser = affectUser;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        IEnumerable<Pokemon> realTargets = affectUser ? new[] { user } : targets;
        foreach (Pokemon target in realTargets)
        {
            target.BattleStats.ChangeStages(changes,user,target);
        }
    }
} 