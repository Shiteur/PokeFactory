using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Technician : Ability
{
    public Technician() : base("Technician", "Boosts the power of weaker moves."){}

    public override Ability Clone() => new Technician();

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        return move.Power <= 60 ? 1.5 : 1.0;
    }
}