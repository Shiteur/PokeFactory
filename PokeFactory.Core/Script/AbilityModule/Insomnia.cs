using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class Insomnia : Ability {
    public Insomnia() : base("Insomnia", "Prevents the Pokémon from falling asleep.") {}

    public override Ability Clone() => new Insomnia();

    public override bool PreventStatus(StatusPrototype status) => status is Sleep;
}