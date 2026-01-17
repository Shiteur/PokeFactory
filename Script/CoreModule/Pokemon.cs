using PokemonGame.DataModule;

namespace PokemonGame.CoreModule;
class Pokemon{
    public PokemonSpecies Species {get;}
    public string Nickname {get; set;}

    public int Level {get; private set;}

    // Stats
    public int MaxPv {get; private set;}
    public int Pv {get; private set;}
    public int Attack {get;  private set;}
    public int Defense {get; private set;}
    public int SpeAttack {get; private set;}
    public int SpeDefense {get; private set;}
    public int Speed {get; private set;}
    public StatBlock IVs {get;}
    public StatBlock EVs {get;}

    // Abilities
    public Ability CurrentAbility {get; private set;}

    public List<Move> Moves {get; private set;}



    // Constructeur
    public Pokemon(PokemonSpecies species, int level){
        Species = species;
        Nickname = species.Name;
        Level = level;

        IVs = StatGenerator.RandomIVs();
        EVs = StatGenerator.EmptyEVs(); // All EVs start at 0
        CalculateStats();
        Pv = MaxPv;

        CurrentAbility = TakeAbility();

        Moves = new List<Move>();
    }

    public void CalculateStats()
    {
        MaxPv = ((IVs.HP + 2* Species.BaseMaxPv + (EVs.HP/4))* Level/100 )+ Level +10;
        Attack = ((IVs.Attack + 2* Species.BaseAttack + (EVs.Attack/4)) * Level/100)+5;
        Defense = ((IVs.Defense + 2* Species.BaseDefense + (EVs.Defense/4)) * Level/100)+5;
        SpeAttack = ((IVs.SpecialAttack + 2* Species.BaseSpeAttack + (EVs.SpecialAttack/4)) * Level/100)+5;
        SpeDefense = ((IVs.SpecialDefense + 2* Species.BaseSpeDefense + (EVs.SpecialDefense/4)) * Level/100)+5;
        Speed = ((IVs.Speed + 2* Species.BaseSpeed + (EVs.Speed/4)) * Level/100)+5;
    }

    private Ability TakeAbility(){
        // Choose an ability from the list
        if(Species.PossibleAbilities.Count == 0) throw new Exception ($"{Nickname} doesen't have any abilities!"); 

        return Species.PossibleAbilities[0]; // For simplicity, just take the first ability
    }

    public void LearnMove(Move move){
        if(Moves.Count >= 4) throw new Exception ($"{Nickname} can't learn more than 4 moves!");
        if(!Species.LearnableMoves.Contains(move)) throw new Exception ($"{Nickname} can't learn the move {move.Name}!");
        Moves.Add(move);
    }

    public void ReplaceMove(Move oldMove, Move newMove){
        if(!Moves.Contains(oldMove)) throw new Exception ($"{Nickname} doesen't know the move {oldMove.Name}!");
        if(!Species.LearnableMoves.Contains(newMove)) throw new Exception ($"{Nickname} can't learn the move {newMove.Name}!");
        Moves.Remove(oldMove);
        Moves.Add(newMove);
    }

    public void TakeDamage(int damage){
        if (damage < 0) damage = 0;
        Pv -= damage;
        if(Pv < 0) Pv = 0;
    }

    public void UseMove(Move move, Pokemon target){
        if(!Moves.Contains(move)  && move.Name != "Struggle") throw new Exception ($"{Nickname} doesen't know the move {move.Name}!");
        Console.WriteLine($"{Nickname} uses {move.Name} on {target.Nickname}!");
    }
}