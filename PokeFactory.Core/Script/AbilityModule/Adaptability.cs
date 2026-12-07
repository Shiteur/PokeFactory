namespace PokemonGame.AbilityModule;
class Adaptability : Ability
{
    public Adaptability() : base("Adaptability","Powers up moves of the same type as the Pokémon."){}
    public override Ability Clone() => new Adaptability();
    public override double ModifyStab(double stab) => stab == 1.5 ? 2.0 : stab;
}