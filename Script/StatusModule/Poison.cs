using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Poison : StatusPrototype
{
    public override string Name => "Poison";
    public override StatusPrototype Clone() => new Poison();
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = Math.Max(1, pokemon.MaxPv / 16);
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by poison and loses {damage} HP!");
    }
}