using PokemonGame.CoreModule;

namespace PokemonGame.AbilityModule;
class ShedSkin : Ability {
    public ShedSkin() : base("Shed Skin", "The Pokémon may heal its own status conditions.") {}

    public override Ability Clone() => new ShedSkin();
    private static readonly Random random = new Random();

    public override void OnTurnEnd(Pokemon pokemon)
    {
        if(pokemon.CurrentStatus?.CanBeCured == true)
        {
            if(random.Next(3) == 0)
            {
                pokemon.CureStatus();
                Console.WriteLine($"{pokemon.Nickname} shed its skin and cured its status condition!");
            }
        }
    }
}