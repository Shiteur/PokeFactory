using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.AbilityModule;
class ElectricSurge : Ability
{
    public ElectricSurge() : base("Electric Surge","Turns the ground into Electric Terrain when the Pokémon enters a battle."){}

    public override Ability Clone() => new ElectricSurge();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiTerrainTrun;
        field.SetTerrain(new ElectricTerrain(),count);
    }

}