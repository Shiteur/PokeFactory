using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class HealEffect : IMoveEffect
{
    private readonly double ratio;

    public HealEffect(double ratio)
    {
        this.ratio=ratio;
    }

    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        int healAmount= (int) (user.MaxPv*ratio);
        if(field.CurrentWeather != null) field.CurrentWeather.ModifyHealingMove(move, user,ref healAmount);
        user.Heal(healAmount);

        Console.WriteLine($"{user.Nickname} recorvered {healAmount} HP!");
    }
}