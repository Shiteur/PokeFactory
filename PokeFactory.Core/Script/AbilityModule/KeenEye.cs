using PokemonGame.StatsModule;

namespace PokemonGame.AbilityModule;
class KeenEye : Ability
{
    public KeenEye() : base("Keen Eye","The Pokémon's keen eyes prevent its accuracy from being lowered."){}
    public override Ability Clone() => new KeenEye();

    public override bool PreventStatLowering(BattleStatsType stat) => stat == BattleStatsType.Accuracy;
}