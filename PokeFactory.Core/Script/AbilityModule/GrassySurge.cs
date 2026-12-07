using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.AbilityModule;
class GrassySurge : Ability
{
    public GrassySurge() : base("Grassy Surge","Turns the ground into Grassy Terrain when the Pokémon enters a battle."){}

    public override Ability Clone() => new GrassySurge();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiTerrainTrun;
        field.SetTerrain(new GrassyTerrain(),count);
    }

}