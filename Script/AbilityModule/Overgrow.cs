using PokemonGame.CoreModule;

namespace PokemonGame.AbilityModule;
class Overgrow : Ability
{
    public Overgrow() : base("Overgrow", "Powers up Grass-type moves when the Pokémon is in trouble."){}

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        return move.Type == PokemonType.Grass && attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
    }
}