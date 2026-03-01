using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.MoveModule;
class MultiTurnLockEffect : IMoveEffect
{
    private readonly int _minTurns;
    private readonly int _maxTurns;
    private readonly bool _causeConfusion;
    public MultiTurnLockEffect(int min, int max, bool causeConfusion)
    {
        _minTurns=min;
        _maxTurns=max;
        _causeConfusion=causeConfusion;
    }

    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        IVolatileStatus? existing = user.VolatileStatuses.OfType<MoveLock>().FirstOrDefault();
        if(existing == null)
        {
            int turns = Random.Shared.Next(_minTurns,_maxTurns+1);

            user.AddVolatileStatus(new MoveLock(move, turns, _causeConfusion),user,field);
        }

        new DamageEffect().Apply(user, targets, move,field);
    }
}