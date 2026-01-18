using PokemonGame.StatsModule;

namespace PokemonGame.CoreModule;
class Nature
{
    public string Name {get;}
    public StatNatureType? IncreasedStat {get;}
    public StatNatureType? DecreasedStat {get;}

    public Nature(string name, StatNatureType? increasedStat, StatNatureType? decreasedStat)
    {
        Name = name;
        IncreasedStat = increasedStat;
        DecreasedStat = decreasedStat;
    }

    public double GetStatModifier(StatNatureType statType)
    {
       if( statType== IncreasedStat) return 1.1;
       if( statType== DecreasedStat) return 0.9;
       return 1.0;
    }
}