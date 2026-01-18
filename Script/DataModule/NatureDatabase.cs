using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.DataModule;
static class NatureDatabase
{
    public static readonly List<Nature> AllNatures = new List<Nature>
    {
        new Nature("Hardy", null, null),
        new Nature("Lonely", StatNatureType.Attack, StatNatureType.Defense),
        new Nature("Brave", StatNatureType.Attack, StatNatureType.Speed),
        new Nature("Adamant", StatNatureType.Attack, StatNatureType.SpeAttack),
        new Nature("Naughty", StatNatureType.Attack, StatNatureType.SpeDefense),
        new Nature("Bold", StatNatureType.Defense, StatNatureType.Attack),
        new Nature("Docile", null, null),
        new Nature("Relaxed", StatNatureType.Defense, StatNatureType.Speed),
        new Nature("Impish", StatNatureType.Defense, StatNatureType.SpeAttack),
        new Nature("Lax", StatNatureType.Defense, StatNatureType.SpeDefense),
        new Nature("Timid", StatNatureType.Speed, StatNatureType.Attack),
        new Nature("Hasty", StatNatureType.Speed, StatNatureType.Defense),
        new Nature("Serious", null, null),
        new Nature("Jolly", StatNatureType.Speed, StatNatureType.SpeAttack),
        new Nature("Naive", StatNatureType.Speed, StatNatureType.SpeDefense),
        new Nature("Modest", StatNatureType.SpeAttack, StatNatureType.Attack),
        new Nature("Mild", StatNatureType.SpeAttack, StatNatureType.Defense),
        new Nature("Quiet", StatNatureType.SpeAttack, StatNatureType.Speed),
        new Nature("Bashful", null, null),
        new Nature("Rash", StatNatureType.SpeAttack, StatNatureType.SpeDefense),
        new Nature("Calm", StatNatureType.SpeDefense, StatNatureType.Attack),
        new Nature("Gentle", StatNatureType.SpeDefense, StatNatureType.Defense),
        new Nature("Sassy", StatNatureType.SpeDefense, StatNatureType.Speed),
        new Nature("Careful", StatNatureType.SpeDefense, StatNatureType.SpeAttack),
        new Nature("Quirky", null, null)
    };

    public static Nature GetRondomNature()
    => AllNatures[Random.Shared.Next(AllNatures.Count)];
}