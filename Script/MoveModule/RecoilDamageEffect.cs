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
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField filed)
    {
        foreach (var target in targets)
        {
            int damage = DamageCalculator.CalculateDamage(move, user, target);
            target.TakeDamage(damage);

            int recoilDamage = (int)(damage * ratio);
            user.TakeDamage(recoilDamage);
            Console.WriteLine($"{user.Nickname} took {recoilDamage} recoil damage!");

            target.CurrentAbility.OnContact(target,user,move);
        }
    }
}