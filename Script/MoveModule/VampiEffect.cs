using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class VampiEffect : IMoveEffect
{
    private readonly double ratio;

    public VampiEffect(double ratio)
    {
        this.ratio=ratio;
    }

    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        Pokemon target = targets.First();
        //Damage effect script
        int damage = DamageCalculator.CalculateDamage(move, user, target, field);
        target.TakeDamage(damage);
        target.CurrentAbility.OnContact(target,user,move, field);

        int healAmount=  (int)(damage*ratio);
        user.Heal(healAmount);

        Console.WriteLine($"{user.Nickname} recorvered {healAmount} HP!");
        user.HeldItem?.OnAfterDamage(user,ref damage);
    }
}