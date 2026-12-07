using PokemonGame.MoveModule;
namespace PokemonGame.FightModule;
class DamageResult
{
    public Move move{get; }
    public int damage{get; }
    public DamageResult(Move move, int damage){
        this.move = move;
        this.damage = damage;
    }

}