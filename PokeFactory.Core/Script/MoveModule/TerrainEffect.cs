using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.MoveModule;
class TerrainEffect : IMoveEffect
{
    private readonly ITerrainEffect terrain;
    public TerrainEffect(ITerrainEffect terrainEffect)
    {
        terrain =terrainEffect;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        int count=5;
        if(user.HeldItem != null) count+=user.HeldItem.ModifiTerrainTrun;
        field.SetTerrain(terrain,count);
    }
}