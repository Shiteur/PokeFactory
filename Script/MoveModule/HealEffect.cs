using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class HealEffect : IMoveEffect
{
    private readonly double ratio;
    private readonly bool basedOnDamage;
    private int lastDamage;

    public HealEffect(double ratio,bool basedOnDamage = false)
    {
        this.ratio=ratio;
        this.basedOnDamage=basedOnDamage;
    }

    public void OnDamageDeal(int damage)
    {
        if(basedOnDamage) lastDamage=damage;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        int healAmount= basedOnDamage? (int)(lastDamage*ratio) : (int) (user.MaxPv*ratio);
        user.Heal(healAmount);

        Console.WriteLine($"{user.Nickname} recorvered {healAmount} HP!");
    }
}