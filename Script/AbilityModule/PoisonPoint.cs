using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class PoisonPoint : Ability
{
    public PoisonPoint() : base("Poison Point","Contact with the Pokémon may poison the attacker."){}

    public override Ability Clone() => new PoisonPoint();

    public override void OnContact(Pokemon holder, Pokemon attacker, Move move)
    {
        if(!move.MakesContact) return;
        if(Random.Shared.Next(100) < 30) attacker.TryApplyStatus(new Poison());
    }
}