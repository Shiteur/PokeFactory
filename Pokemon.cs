class Pokemon{
    public string Name {get;}
    public string Nickname {get; set;}
    public string Type1 {get;}
    public string Type2 {get;}

    public int Level {get; private set;}

    // Stats
    public int MaxPv {get; private set;}
    public int Pv {get; private set;}
    public int Attack {get;}
    public int Defense {get;}
    public int SpeAttack {get;}
    public int SpeDefense {get;}
    public int Speed {get;}

    // Moves
    public List<Move> Moves {get;}

    public void TakeDamage(int damage){

    }

    public void UseMove(Move move){
        
    }
}