using PokemonGame.CoreModule;

namespace PokemonGame.AbilityModule;
class Blaze : Ability
{
    public Blaze() : base("Blaze", "Powers up Fire-type moves when the Pokémon is in trouble."){}

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        return move.Type == PokemonType.Fire && attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
    }
}