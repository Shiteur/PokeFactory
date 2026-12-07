using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Sturdy : Ability
{
    public Sturdy(): base("Sturdy","The Pokémon cannot be knocked out by a single hit as long as its HP is full. One-hit KO moves will also fail to kock il out."){}

    public override Ability Clone() => new Sturdy();

    public override void OnBeforeDamage(Pokemon holder, Pokemon attacker, Move move, ref int damage)
    {
        if(holder.Pv == holder.MaxPv && damage>= holder.Pv) damage = holder.Pv-1;
    }
}