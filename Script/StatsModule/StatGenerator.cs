static class StatGenerator{
    private static Random random = new Random();

    public static StatBlock RandomIVs(){
        return new StatBlock(
            random.Next(0, 32), // HP
            random.Next(0, 32), // Attack
            random.Next(0, 32), // Defense
            random.Next(0, 32), // Special Attack
            random.Next(0, 32), // Special Defense
            random.Next(0, 32)  // Speed
        );
    }
    public static StatBlock EmptyEVs(){
        return new StatBlock(0,0,0,0,0,0);
    }
}