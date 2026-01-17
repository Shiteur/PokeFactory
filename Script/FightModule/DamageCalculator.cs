using PokemonGame.CoreModule;
namespace PokemonGame.FightModule;
class DamageCalculator
{
    public Move move{get; }
    public int damage{get; }
    public DamageCalculator(Move move, int damage){
        this.move = move;
        this.damage = damage;
    }
}