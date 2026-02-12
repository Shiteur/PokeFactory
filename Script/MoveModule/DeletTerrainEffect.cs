using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.MoveModule;
class DeletTerrainEffect : IMoveEffect
{
    
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        if(field.CurrentTerrain != null)
        field.EndTerrain();
    }
}