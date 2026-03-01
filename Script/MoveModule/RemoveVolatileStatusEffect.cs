using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.MoveModule;
class RemoveVolatileStatusEffect : IMoveEffect
{
    public readonly string Name;
    public readonly bool affectUser;
    public RemoveVolatileStatusEffect(string volatileName,bool affectUser)
    {
        Name = volatileName;
        this.affectUser = affectUser;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move,BattleField filed)
    {
        IEnumerable<Pokemon> realTargets = affectUser ? new[] { user } : targets;
        foreach (Pokemon target in realTargets)
        {
            foreach(IVolatileStatus v in target.VolatileStatuses)
            {
                if(v.Name == Name)
                {
                    v.OnRemove(target,filed);
                    target.VolatileStatuses.Remove(v);
                }
            }
        }
    }
}