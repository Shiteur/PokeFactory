using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class RecoilEffect : IMoveEffect
{
    private readonly double ratio;
    public RecoilEffect(double ratio)
    {
        this.ratio = ratio;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField filed)
    {
        int recoilDamage = (int)(user.MaxPv * ratio);
        user.TakeDamage(recoilDamage);
        Console.WriteLine($"{user.Nickname} took {recoilDamage} recoil damage!");
    }
}