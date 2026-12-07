using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.BattleModule;

namespace PokemonGame.AbilityModule;
class EarlyBird : Ability {
    public EarlyBird() : base("Early Bird", "") {}

    public override Ability Clone() => new EarlyBird();

    public override void OnStatusApplied(Pokemon pokemon, StatusPrototype status, Pokemon? source,BattleField field)
    {
        if( status is Sleep sleep)
        {
            sleep.ReduceDuration(0.5);
        }
    }
}