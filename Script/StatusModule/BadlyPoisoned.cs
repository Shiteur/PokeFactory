using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class BadlyPoisoned : StatusPrototype
{
    public override string Name => "Badly Poisoned";
    public override StatusPrototype Clone() => new BadlyPoisoned();
    private int turnCount = 1;
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = pokemon.MaxPv / 16 * turnCount;
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by badly poison and loses {damage} HP!");
        turnCount++;
    }
    public override void OnSwitchIn(Pokemon pokemon)
    {
        turnCount = 1;
    }
}