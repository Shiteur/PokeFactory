using PokemonGame.StatsModule;

namespace PokemonGame.AbilityModule;
class HyperCutter : Ability
{
    public HyperCutter() : base("Hyper Cutter","The Pokémon's prized, mighty pincers prevent other Pokémon from"){}

    public override Ability Clone() => new HyperCutter();
    public override bool PreventStatLowering(BattleStatsType stat) => stat == BattleStatsType.Attack;
}