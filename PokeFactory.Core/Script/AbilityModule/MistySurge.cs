using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.AbilityModule;
class MistySurge : Ability
{
    public MistySurge() : base("Misty Surge","Turns the ground into Misty Terrain when the Pokémon enters a battle."){}

    public override Ability Clone() => new MistySurge();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiTerrainTrun;
        field.SetTerrain(new MistyTerrain(),count);
    }

}