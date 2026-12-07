using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Overgrow : Ability
{
    public Overgrow() : base("Overgrow", "Powers up Grass-type moves when the Pokémon is in trouble."){}

    public override Ability Clone() => new Overgrow();

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        foreach(var moveType in move.Type)
        {
            if(moveType == PokemonType.Grass)
            {
                return attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
            }
        }
        return 1.0;
    }
}