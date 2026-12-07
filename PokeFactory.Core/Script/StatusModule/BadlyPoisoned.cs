using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class BadlyPoisoned : StatusPrototype
{
    public override string Name => "Badly Poisoned";
    public override StatusPrototype Clone() => new BadlyPoisoned();
    private int turnCount = 1;
    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = Math.Max(1, pokemon.MaxPv * turnCount / 16);
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by badly poison and loses {damage} HP!");
        turnCount = Math.Min(turnCount + 1, 16);
    }
    public override void OnSwitchIn(Pokemon pokemon)
    {
        turnCount = 1;
    }
}