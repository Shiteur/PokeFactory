using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.MoveModule;
class VolatileStatusEffect : IMoveEffect
{
    private readonly Func<IVolatileStatus> factory;

    public VolatileStatusEffect(Func<IVolatileStatus> factory)
    {
        this.factory = factory;
    }

    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        foreach (var target in targets)
        {
            target.AddVolatileStatus(factory(), user, field);
        }
    }
}