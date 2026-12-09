using PokemonGame.CoreModule;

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
        {
            Journal.Log($"The {stat} stage changed to {stages[stat]}!");
            BattleEvents.RaiseStateChanged();
        }
            
    }
    public void ChangeStages(IEnumerable<StatStageChange> changes,Pokemon user, Pokemon target)
    {
        foreach (var change in changes)
        {
            if (target == user || !target.CurrentAbility.PreventStatLowering(change.StatType))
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