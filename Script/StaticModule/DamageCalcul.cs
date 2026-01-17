class DamageCalcul
{
    public Move move{get; }
    public int damage{get; }
    public DamageCalcul(Move move, int damage){
        this.move = move;
        this.damage = damage;
    }
}