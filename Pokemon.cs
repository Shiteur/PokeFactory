class Pokemon{
    public string Name {get;}
    public string Nickname {get; set;}
    public PokemonType Type1 {get;}
    public PokemonType Type2 {get;}

    public int Level {get; private set;}

    // Stats
    public int MaxPv {get; private set;}
    public int Pv {get; private set;}
    public int Attack {get;}
    public int Defense {get;}
    public int SpeAttack {get;}
    public int SpeDefense {get;}
    public int Speed {get;}

    // Abilities
    public List<Ability> Abilities {get;}
    public Ability CurrentAbility {get; private set;}

    // Moves
    public List<Move> Moves {get;}

    // Constructeur
    public Pokemon(string name, PokemonType type1, PokemonType type2, int level, int maxPv, int attack, int defense, int speAttack, int speDefense, int speed, List<Ability> abilities, List<Move> moves){
        Name = name;
        Nickname = name;
        Type1 = type1;
        Type2 = type2;
        Level = level;

        MaxPv = maxPv;
        Pv = maxPv;
        Attack = attack;
        Defense = defense;
        SpeAttack = speAttack;
        SpeDefense = speDefense;
        Speed = speed;

        Abilities = abilities;
        CurrentAbility = TakeAbility();

        Moves = moves;
    }

    private Ability TakeAbility(){
        // Choose an ability from the list
        if(Abilities.Count == 0) throw new Exception ($"{Nickname} doesen't have any abilities!"); 
        
        return Abilities[0]; // For simplicity, just take the first ability
    }

    public void TakeDamage(int damage){
        if (damage < 0) damage = 0;
        Pv -= damage;
        if(Pv < 0) Pv = 0;
    }

    public void UseMove(Move move, Pokemon target){
        if(!Moves.Contains(move)) throw new Exception ($"{Nickname} doesen't know the move {move.Name}!");
        Console.WriteLine($"{Nickname} uses {move.Name} on {target.Nickname}!");
    }
}