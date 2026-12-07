using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class ChanceEffect : IMoveEffect
{
    private readonly int chance;
    private readonly IMoveEffect effect;
    private static readonly Random random = new();

    public ChanceEffect(int chance, IMoveEffect effect)
    {
        this.chance = chance;
        this.effect = effect;
    }

    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        if (random.Next(100) < chance)
        {
            effect.Apply(user, targets, move, field);
        }
    }
}