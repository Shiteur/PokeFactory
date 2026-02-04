using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class FlameBody : Ability
{
    public FlameBody() : base("Flame Body","Contact with the Pokémon may burn the attacker."){}

    public override Ability Clone() => new FlameBody();

    public override void OnContact(Pokemon holder, Pokemon attacker, Move move)
    {
        if(!move.MakesContact) return;
        if(Random.Shared.Next(100) < 30) attacker.TryApplyStatus(new Burn());
    }
}