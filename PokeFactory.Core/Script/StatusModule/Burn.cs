using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Burn : StatusPrototype
{
    public override string Name => "Burn";
    public override StatusPrototype Clone() => new Burn();

    public override bool IsDamagingOverTime => true;
    public override bool ReducesPhysicalDamage => true;
    public override int StrategicValue => 4;

    public override void OnTurnEnd(Pokemon pokemon)
    {
        int damage  = Math.Max(1, pokemon.MaxPv / 16);
        pokemon.TakeDamage(damage);
        Console.WriteLine($"{pokemon.Nickname} is hurt by its burn and loses {damage} HP!");
    }
}