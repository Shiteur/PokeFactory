using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class KnockOffEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        Pokemon target = targets.First();

        bool hasItem = target.HeldItem != null;
        if (hasItem) move.Power = (int) (move.Power * 1.5);

        new DamageEffect().Apply(user,targets, move, field);

        if (hasItem)
        {
            Console.WriteLine($"{target.Nickname} lost its {target.HeldItem}");
            target.HeldItem = null;
        }
    }
}