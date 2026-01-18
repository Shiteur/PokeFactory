using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Poison : StatusPrototype
{
    public override string Name => "Poison";
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = (int)Math.Floor(pokemon.MaxPv / 8.0);
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by poison and loses {damage} HP!");
    }
}