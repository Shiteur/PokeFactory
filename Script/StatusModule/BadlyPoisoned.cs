using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class BadlyPoisoned : StatusPrototype
{
    public override string Name => "Badly Poisoned";
    private int turnCount =1;
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = (int)Math.Floor(pokemon.MaxPv / 16.0) * turnCount;
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by badly poison and loses {damage} HP!");
        turnCount++;
    }
}