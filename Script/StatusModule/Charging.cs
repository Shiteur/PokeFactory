using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Charging : IVolatileStatus
{
    public string Name => "Charging";
    public bool IsFinished => true;
    public bool OnBeforeMove(Pokemon pokemon)
    {
        Console.WriteLine($"{pokemon.Nickname} is charging energy!");
        return false;
    }
    public void OnTurnEnd(Pokemon pokemon) { }
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target) { }
}