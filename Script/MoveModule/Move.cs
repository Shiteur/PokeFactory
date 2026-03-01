using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
namespace PokemonGame.MoveModule;
class Move{
    public string Name {get;}
    public IReadOnlyList<PokemonType> Type {get;}
    public MoveCategory Category {get;}
    public int Power {get; set;}
    public int Accuracy {get; set;}
    public int Priority{get;}
    public int PP {get; private set;}
    public int MaxPP {get;}
    public int CritStage{get;}
    public bool NeverMiss{get; set;}

    public MoveTarget Target {get;}
    public List<IMoveEffect> Effects {get;}

    public bool MakesContact{get;}

    public Move(string name, IReadOnlyList<PokemonType> type, MoveCategory category, int power, int accuracy, int maxPP, MoveTarget target, IEnumerable<IMoveEffect> effects, int priority=0,int critStage=0,bool neverMiss=false,bool makesContact=false){
        Name = name;
        Type = type;
        Category = category;
        Power = power;
        Accuracy = accuracy;
        Priority = priority;
        MaxPP = maxPP;
        PP = maxPP;
        CritStage=critStage;
        NeverMiss=neverMiss;
        Target = target;
        Effects = effects.ToList();
        MakesContact = makesContact;
    }

    public bool HasPP => PP > 0;
    public void UsePP(){
        if(PP <= 0) throw new Exception ($"No PP left for move {Name}!");
        PP--;
    }

    public Move Clone() => new Move(Name, Type, Category, Power,  Accuracy,  MaxPP,  Target, Effects,Priority,CritStage,NeverMiss,MakesContact);
}