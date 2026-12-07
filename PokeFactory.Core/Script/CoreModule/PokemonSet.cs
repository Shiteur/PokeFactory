using PokemonGame.AbilityModule;
using PokemonGame.DataModule;
using PokemonGame.ItemModule;
using PokemonGame.MoveModule;

namespace PokemonGame.CoreModule;
sealed class PokemonSet
{
    public string Name {get;}
    public PokemonSpecies Species { get; }
    public bool Gender{get;}

    public string? NicknamePoke {get;}
    public int Level{get;}
    public string NatureName{get;}
    public StatBlock IVs {get;}
    public StatBlock EVs {get;}

    public string AbilityName{get;}
    public IReadOnlyList<string> MovesName{get;}

    public string? HeldItemName{get;}

    public PokemonSet(string name, PokemonSpecies species, int level, string nature, StatBlock ivs, StatBlock evs, string abilityName, IEnumerable<string> movesName,bool gender=false, string? heldItemName=null, string? nicknamePoke=null)
    {
        Name = name;
        Species = species;
        NicknamePoke = nicknamePoke;
        Level = level;
        NatureName = nature;
        IVs = ivs;
        EVs = evs;
        AbilityName = abilityName;
        Gender=gender;

        HeldItemName = heldItemName;

        CheckMoves(movesName);
        MovesName = movesName.ToList();
    }
    private void CheckMoves(IEnumerable<string> movesName)
    {
        List<string>list= movesName.ToList();
        if(list.Count > 4) throw new Exception($"Invalid set. A valid Set must have 4 moves, Actually {list.Count}");
        if(!list.All(m => Species.LearnableMoves.Any(M => M.Name == m))) throw new Exception("Illegal move in set");
    }
}