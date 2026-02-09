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
        foreach (var target in targets)
        {
            int damage = DamageCalculator.CalculateDamage(move, user, target);
            target.TakeDamage(damage);

            int healAmount=  (int)(damage*ratio);
            user.Heal(healAmount);

            Console.WriteLine($"{user.Nickname} recorvered {healAmount} HP!");

            target.CurrentAbility.OnContact(target,user,move);
        }
    }
}