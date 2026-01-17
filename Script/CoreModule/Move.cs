namespace PokemonGame.CoreModule;
class Move{
    public string Name {get;}
    public PokemonType Type {get;}
    public MoveCategory Category {get;}
    public int Power {get;}
    public int Accuracy {get;}
    public int PP {get; private set;}
    public int MaxPP {get;}

    public Move(string name, PokemonType type, MoveCategory category, int power, int accuracy, int maxPP){
        Name = name;
        Type = type;
        Category = category;
        Power = power;
        Accuracy = accuracy;
        MaxPP = maxPP;
        PP = maxPP;
    }

    public bool HasPP => PP > 0;
    public void UsePP(){
        if(PP <= 0) throw new Exception ($"No PP left for move {Name}!");
        PP--;
    }
}