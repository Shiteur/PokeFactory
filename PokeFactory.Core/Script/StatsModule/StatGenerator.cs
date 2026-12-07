using System.Security.Cryptography;
using PokemonGame.BattleModule;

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
    public static StatBlock EmptyEVs() => new StatBlock(0,0,0,0,0,0);
    
    public static StatBlock PerfectIVs() => new StatBlock(31,31,31,31,31,31);

    public static StatBlock CustomBlockIVs(int pv, int ack, int def, int speAck, int speDef, int speed)
    {
        int[] ivs={pv,ack,def,speAck,speDef,speed};
        if(ivs.Any(i=> i<0 || i> 31))throw new Exception("Invalide IVs number!");
        return new StatBlock(pv, ack,def, speAck, speDef, speed);
    }
    public static StatBlock CustomBlockEVs(int pv,int ack, int def, int speAck, int speDef, int speed)
    {
        int[] ivs={pv,ack,def,speAck,speDef,speed};
        if(ivs.Any(i=> i<0 || i> 252))throw new Exception("Invalide EVs number!");
        if(pv+ack+def+speAck+speDef+speed > 510)throw new Exception("A Pokemon can't have more than 510 evs!");
        return new StatBlock(pv, ack,def, speAck, speDef, speed);
    }
}