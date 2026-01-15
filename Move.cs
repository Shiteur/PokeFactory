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

    public bool Use(){
        if(PP <= 0) return false;
        PP--;
        return true;
    }
}