class Pokemon{
    public PokemonSpecies Species {get;}
    public string Nickname {get; set;}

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
    public Ability CurrentAbility {get; private set;}

    public List<Move> Moves {get; private set;}



    // Constructeur
    public Pokemon(PokemonSpecies species, int level){
        Species = species;
        Nickname = species.Name;
        Level = level;

        MaxPv = Species.BaseMaxPv;
        Pv = MaxPv;
        Attack = Species.BaseAttack;
        Defense = Species.BaseDefense;
        SpeAttack = Species.BaseSpeAttack;
        SpeDefense = Species.BaseSpeDefense;
        Speed = Species.BaseSpeed;

        CurrentAbility = TakeAbility();

        Moves = new List<Move>();
    }

    private Ability TakeAbility(){
        // Choose an ability from the list
        if(Species.PossibleAbilities.Count == 0) throw new Exception ($"{Nickname} doesen't have any abilities!"); 

        return Species.PossibleAbilities[0]; // For simplicity, just take the first ability
    }

    public void LearnMove(Move move){
        if(Moves.Count >= 4) throw new Exception ($"{Nickname} can't learn more than 4 moves!");
        Moves.Add(move);
    }

    public void ReplaceMove(Move oldMOve, Move newMove){
        if(!Moves.Contains(oldMOve)) throw new Exception ($"{Nickname} doesen't know the move {oldMOve.Name}!");
        Moves.Remove(oldMOve);
        Moves.Add(newMove);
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