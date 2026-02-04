using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class Synchronise : Ability {
    public Synchronise() : base("Synchronise", "The Pokémon passes on a status condition to the foe.") {}

    public override Ability Clone() => new Synchronise();

    public override void OnStatusApplied(Pokemon pokemon, StatusPrototype status, Pokemon? source)
    {
        if(source == null) return;
        if(!status.isSynchronizable) return;
        source.TryApplyStatus(status.Clone(), force: false, source: pokemon);
    }
}