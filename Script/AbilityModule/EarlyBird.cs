using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class EarlyBird : Ability {
    public EarlyBird() : base("Early Bird", "") {}

    public override Ability Clone() => new EarlyBird();

    public override void OnStatusApplied(Pokemon pokemon, StatusPrototype status, Pokemon? source)
    {
        if( status is Sleep sleep)
        {
            sleep.ReduceDuration(0.5);
        }
    }
}