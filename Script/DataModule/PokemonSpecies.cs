using PokemonGame.CoreModule;
using PokemonGame.AbilityModule;
using PokemonGame.MoveModule;

namespace PokemonGame.DataModule;
class PokemonSpecies{
    public string Name {get;}
    public int MaleRate {get;}
    public PokemonType Type1 {get;}
    public PokemonType Type2 {get;}

    public int BaseMaxPv {get;}
    public int BaseAttack {get;}
    public int BaseDefense {get;}
    public int BaseSpeAttack {get;}
    public int BaseSpeDefense {get;}
    public int BaseSpeed {get;}

    public IReadOnlyList<Ability> PossibleAbilities {get;}
    public IReadOnlyList<Move> LearnableMoves {get;}

    public PokemonSpecies(string name,int maleRate, PokemonType type1, PokemonType type2, int baseMaxPv, int baseAttack, int baseDefense, int baseSpeAttack, int baseSpeDefense, int baseSpeed, List<Ability> possibleAbilities, List<Move> learnableMoves){
        Name = name;
        MaleRate=maleRate;
        Type1 = type1;
        Type2 = type2;

        BaseMaxPv = baseMaxPv;
        BaseAttack = baseAttack;
        BaseDefense = baseDefense;
        BaseSpeAttack = baseSpeAttack;
        BaseSpeDefense = baseSpeDefense;
        BaseSpeed = baseSpeed;

        PossibleAbilities = possibleAbilities;
        LearnableMoves = learnableMoves;
    }
}