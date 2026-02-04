using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.AbilityModule;
class SpeedBoost : Ability
{
    public SpeedBoost() : base("Speed Boost","The Pokémon's Speed stat is boosted every turn."){}

    public override Ability Clone() => new SpeedBoost();

    public override void OnTurnEnd(Pokemon pokemon)
    {
        pokemon.BattleStats.ChangeStage(BattleStatsType.Speed,1);
    }
}