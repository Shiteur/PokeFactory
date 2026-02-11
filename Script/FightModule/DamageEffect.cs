using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.FightModule;
class DamageEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        foreach (var target in targets)
        {
            int damage = DamageCalculator.CalculateDamage(move, user, target);
            target.TakeDamage(damage);
            target.CurrentAbility.OnContact(target,user,move);
            user.HeldItem?.OnAfterDamage(user,ref damage);
        }
    }
}