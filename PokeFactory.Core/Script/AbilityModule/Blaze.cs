using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Blaze : Ability
{
    public Blaze() : base("Blaze", "Powers up Fire-type moves when the Pokémon is in trouble."){}

    public override Ability Clone() => new Blaze();
    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        foreach(var moveType in move.Type)
        {
            if(moveType == PokemonType.Fire)
            {
                return attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
            }
        }
        return 1.0;
    }
}