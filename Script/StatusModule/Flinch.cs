using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Flinch : IVolatileStatus
{
    public string Name => "Flinch";
    public bool IsFinished => true;
    public bool OnBeforeMove(Pokemon pokemon)
    {
        Console.WriteLine($"{pokemon.Nickname} flinched and couldn't move!");
        return false;
    }
    public void OnTurnEnd(Pokemon pokemon){}
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target) { }
}