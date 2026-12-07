using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
namespace PokemonGame.MoveModule;
class CureStatusEffect : IMoveEffect
{
    private readonly bool cureUser;
    private readonly bool force;
    public CureStatusEffect(bool cureUser = true, bool force = false)
    {
        this.cureUser = cureUser;
        this.force = force;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {

        var realTargets = cureUser ? new[] { user } : targets;
        foreach (var target in realTargets)
        {
            if(target.CurrentStatus == null) continue;
            if(!force && !target.CurrentStatus.CanBeCured) continue;
            target.CureStatus();
        }
    }
}