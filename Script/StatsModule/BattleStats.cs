namespace PokemonGame.StatsModule;
class BattleStats
{
    private readonly Dictionary<BattleStatsType, int> stages = new();
    public BattleStats()
    {
        foreach (BattleStatsType statType in Enum.GetValues(typeof(BattleStatsType)))
        {
            stages[statType] = 0;
        }
    }
    public int GetStage(BattleStatsType stat) => stages[stat];

    public void ChangeStage(BattleStatsType stat, int amount)
    {
        int old = stages[stat];
        stages[stat] = Math.Clamp(old + amount, -6, 6);

        if(stages[stat] != old)
            Console.WriteLine($"The {stat} stage changed to {stages[stat]}!");
    }
    public void ChangeStages(IEnumerable<StatStageChange> changes)
    {
        foreach (var change in changes)
        {
            ChangeStage(change.StatType, change.Amount);
        }
    }
    public void ResetStat()
    {
        foreach (BattleStatsType statType in Enum.GetValues(typeof(BattleStatsType)))
        {
            stages[statType] = 0;
        }
    }
}