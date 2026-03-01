using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.StatusModule;
class MoveLock : IVolatileStatus
{
    public string Name => "MoveLock";
    private readonly Move _lockMove;
    private int _remainingTurns;
    private bool _causeConfusion;
    public bool IsFirstTrun {get; private set;} = true;

    public bool IsFinished => _remainingTurns <= 0;
    public Move LockMove => _lockMove;
    public MoveLock(Move move, int turns, bool causeConfusion)
    {
        _lockMove=move;
        _remainingTurns=turns;
        _causeConfusion=causeConfusion;
    }
    public bool OnBeforeMove(Pokemon pokemon){return true;}
    public void OnTurnEnd(Pokemon pokemon)
    {
        _remainingTurns--;
        IsFirstTrun= false;
    }
    public void OnMoveLocked(Pokemon pokemon, ref Move move, BattleField field)
    {
        move = _lockMove;
    }
    public void OnApply(Pokemon target, Pokemon? source){}
    public void OnRemove(Pokemon target, BattleField field)
    {
        if(_causeConfusion) target.AddVolatileStatus(new Confusion(), target, field);
    }
}