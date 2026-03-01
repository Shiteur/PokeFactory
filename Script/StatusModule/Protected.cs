using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.MoveModule;

namespace PokemonGame.StatusModule;
class Protected : IVolatileStatus
{
    public string Name => "Protected";
    public bool IsFinished => true;
    public bool OnBeforeMove(Pokemon pokemon)=> true;
    public void OnTurnEnd(Pokemon pokemon){}
    public void OnMoveLocked(Pokemon pokemon, ref Move move, BattleField field){}
    public void OnApply(Pokemon target, Pokemon? source) { }
    public void OnRemove(Pokemon target, BattleField field)
    {
        target.VolatileStatuses.Add(new HasProtected());
    }
}