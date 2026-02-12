using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class RecoilDamageEffect : IMoveEffect
{
    private readonly double ratio;
    public RecoilDamageEffect(double ratio)
    {
        this.ratio = ratio;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        Pokemon target = targets.First();
        //Damage effect script
        int damage = DamageCalculator.CalculateDamage(move, user, target, field);
        target.TakeDamage(damage);
        target.CurrentAbility.OnContact(target,user,move, field);

        int recoilDamage = (int)(damage * ratio);
        user.TakeDamage(recoilDamage);
        Console.WriteLine($"{user.Nickname} took {recoilDamage} recoil damage!");
        user.HeldItem?.OnAfterDamage(user,ref damage);

    }
}