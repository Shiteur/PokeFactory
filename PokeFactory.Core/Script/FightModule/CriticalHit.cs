static class CriticalHit
{
    private static readonly Random random = new Random();

    public static bool IsCritical(int critStage = 0)
    {
        int luck = critStage switch
        {
            0 => 16,   // Standard chance: 1/16
            1 => 8,    // Increased chance: 1/8
            2 => 4,    // High chance: 1/4
            _ => 2     // Maximum chance: 1/2
        };
        return random.Next(luck) == 0;
    }
}