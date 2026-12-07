using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Levitate : Ability
{
    public Levitate(): base("Levitate","By floating in the air, the Pokémon receives full immunity to all Ground-type moves."){}

    public override Ability Clone() => new Levitate();

    public override void OnBeforeDamage(Pokemon holder, Pokemon attacker, Move move, ref int damage)
    {
        if(move.Type.Contains(PokemonType.Ground)) damage=0;
    }
}