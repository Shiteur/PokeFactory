using PokemonGame.CoreModule;

namespace PokemonGame.AbilityModule;
class Swarm : Ability
{
    public Swarm() : base("Swarm", "Powers up Bug-type moves when the Pokémon is in trouble."){}

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        return move.Type == PokemonType.Bug && attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
    }
}