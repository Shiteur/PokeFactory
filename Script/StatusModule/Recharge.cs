using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Recharge : IVolatileStatus
{
    public string Name => "Recharge";
    public bool IsFinished => true;
    public bool OnBeforeMove(Pokemon pokemon)
    {
        Console.WriteLine($"{pokemon.Nickname} is recharging and can't move!");
        return false;
    }
    public void OnTurnEnd(Pokemon pokemon) { }
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target) { }
}