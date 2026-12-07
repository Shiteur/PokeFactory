using PokemonGame.StatusModule;

namespace PokemonGame.AbilityModule;
class VitalSpirit : Ability {
    public VitalSpirit() : base("Vital Spirit", "Prevents the Pokémon from falling asleep.") {}

    public override Ability Clone() => new VitalSpirit();

    public override bool PreventStatus(StatusPrototype status) => status is Sleep;
}