using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Protected : IVolatileStatus
{
    public string Name => "Protected";
    public bool IsFinished => true;
    public bool OnBeforeMove(Pokemon pokemon)=> true;
    public void OnTurnEnd(Pokemon pokemon){}
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target)
    {
        target.AddVolatileStatus(new HasProtected(),target);
    }
}