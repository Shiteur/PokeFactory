using PokemonGame.AbilityModule;
using PokemonGame.DataModule;
using PokemonGame.ItemModule;
using PokemonGame.MoveModule;

namespace PokemonGame.CoreModule;
sealed class PokemonSet
{
    public string Name {get;}
    public PokemonSpecies Species { get; }

    public string? NicknamePoke {get;}
    public int Level{get;}
    public Nature Nature{get;}
    public StatBlock IVs {get;}
    public StatBlock EVs {get;}

    public string AbilityName{get;}
    public IReadOnlyList<string> MovesName{get;}

    public IHeldItem? HeldItem{get;}

    public PokemonSet(string name, PokemonSpecies species, string? nicknamePoke, int level, Nature nature, StatBlock ivs, StatBlock evs, string abilityName, IEnumerable<string> movesName, IHeldItem? heldItem)
    {
        Name = name;
        Species = species;
        NicknamePoke = nicknamePoke;
        Level = level;
        Nature = nature;
        IVs = ivs;
        EVs = evs;
        AbilityName = abilityName;

        HeldItem = heldItem;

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