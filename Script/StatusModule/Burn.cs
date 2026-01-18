using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Burn : StatusPrototype
{
    public override string Name => "Burn";
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = (int)Math.Floor(pokemon.MaxPv / 16.0);
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by its burn and loses {damage} HP!");
    }
}