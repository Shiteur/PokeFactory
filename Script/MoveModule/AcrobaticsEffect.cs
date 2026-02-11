using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class AcrobaticsEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        if (user.HeldItem== null) move.Power = (int) (move.Power * 2);

        new DamageEffect().Apply(user,targets, move, field);
    }
}