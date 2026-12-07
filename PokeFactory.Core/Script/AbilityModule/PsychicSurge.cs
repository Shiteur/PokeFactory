using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.AbilityModule;
class PsychicSurge : Ability
{
    public PsychicSurge() : base("Psychic Surge","Turns the ground into Psychic Terrain when the Pokémon enters a battle."){}

    public override Ability Clone() => new PsychicSurge();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiTerrainTrun;
        field.SetTerrain(new PsychicTerrain(),count);
    }

}