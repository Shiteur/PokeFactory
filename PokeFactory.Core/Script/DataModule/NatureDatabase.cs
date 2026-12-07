using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.DataModule;
static class NatureDatabase
{
    private static readonly Dictionary<string,Nature> _natures = new();

    static NatureDatabase(){
        Register(new Nature("Hardy", null, null));
        Register(new Nature("Lonely", StatNatureType.Attack, StatNatureType.Defense));
        Register(new Nature("Brave", StatNatureType.Attack, StatNatureType.Speed));
        Register(new Nature("Adamant", StatNatureType.Attack, StatNatureType.SpeAttack));
        Register(new Nature("Naughty", StatNatureType.Attack, StatNatureType.SpeDefense));
        Register(new Nature("Bold", StatNatureType.Defense, StatNatureType.Attack));
        Register(new Nature("Docile", null, null));
        Register(new Nature("Relaxed", StatNatureType.Defense, StatNatureType.Speed));
        Register(new Nature("Impish", StatNatureType.Defense, StatNatureType.SpeAttack));
        Register(new Nature("Lax", StatNatureType.Defense, StatNatureType.SpeDefense));
        Register(new Nature("Timid", StatNatureType.Speed, StatNatureType.Attack));
        Register(new Nature("Hasty", StatNatureType.Speed, StatNatureType.Defense));
        Register(new Nature("Serious", null, null));
        Register(new Nature("Jolly", StatNatureType.Speed, StatNatureType.SpeAttack));
        Register(new Nature("Naive", StatNatureType.Speed, StatNatureType.SpeDefense));
        Register(new Nature("Modest", StatNatureType.SpeAttack, StatNatureType.Attack));
        Register(new Nature("Mild", StatNatureType.SpeAttack, StatNatureType.Defense));
        Register(new Nature("Quiet", StatNatureType.SpeAttack, StatNatureType.Speed));
        Register(new Nature("Bashful", null, null));
        Register(new Nature("Rash", StatNatureType.SpeAttack, StatNatureType.SpeDefense));
        Register(new Nature("Calm", StatNatureType.SpeDefense, StatNatureType.Attack));
        Register(new Nature("Gentle", StatNatureType.SpeDefense, StatNatureType.Defense));
        Register(new Nature("Sassy", StatNatureType.SpeDefense, StatNatureType.Speed));
        Register(new Nature("Careful", StatNatureType.SpeDefense, StatNatureType.SpeAttack));
        Register(new Nature("Quirky", null, null));
    }

    private static void Register(Nature nature) => _natures[nature.Name] = nature;

    public static Nature Get(string name)
    {
        if(!_natures.ContainsKey(name)) throw new Exception($"Nature {name} not found!");
        return _natures[name];
    }

    public static Nature GetRondomNature() => _natures.Values.ElementAt(Random.Shared.Next(_natures.Count));
}