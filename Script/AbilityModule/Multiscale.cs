using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Multiscale : Ability
{
    public Multiscale() : base("Multiscale","Reduces the amount of damage the Pokémon takes while its HP is full."){}
    public override Ability Clone() => new Multiscale();
    public override void OnBeforeDamage(Pokemon holder, Pokemon attacker, Move move, ref int damage)
    {
        if(holder.Pv == holder.MaxPv) damage /=2;
    }
}