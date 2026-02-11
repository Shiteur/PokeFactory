using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class HasProtected : IVolatileStatus
{
    public string Name => "HasProtected";
    public bool IsFinished {get; private set;}
    public bool OnBeforeMove(Pokemon pokemon)
    {
        IsFinished = true;
        return true;
    }
    public void OnTurnEnd(Pokemon pokemon){}
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target) { }
}