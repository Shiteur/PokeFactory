namespace PokemonGame.StatsModule;
class StatStageChange
{
    public BattleStatsType StatType { get; }
    public int Amount { get; }

    public StatStageChange(BattleStatsType statType, int amount)
    {
        StatType = statType;
        Amount = amount;
    }
}