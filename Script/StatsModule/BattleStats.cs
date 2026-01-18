namespace PokemonGame.StatsModule;
class BattleStats
{
    public int AttackStage {get; private set;}
    public int DefenseStage {get; private set;}
    public int SpeAttackStage {get; private set;}
    public int SpeDefenseStage {get; private set;}
    public int SpeedStage {get; private set;}
    public int AccuracyStage {get; private set;}
    public int EvasionStage {get; private set;}

    public void ChangeStat(ref int statStage, int change)
    {
        statStage = Math.Clamp(statStage + change, -6, 6);
    }
}