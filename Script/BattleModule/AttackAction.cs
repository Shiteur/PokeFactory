using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.BattleModule;
class AttackAction : BattleAction
{
    private Move _move;
    public Move Move => _move;

    public AttackAction(Pokemon user, Move move) : base(user, move.Priority)
    {
        _move=move;
    }

    public override void Execute(BattleField field)
    {
        if(User.Pv <= 0)return; //A dead pokemon can't attack

        IEnumerable<Pokemon> targets = ResolveTargets(field);

        Console.WriteLine($"{User.Nickname} used {_move.Name}!");
        _move.UsePP();

        foreach(IMoveEffect effect in _move.Effects)
        {
            effect.Apply(User,targets,_move, field);
        }

    }

    private IEnumerable<Pokemon> ResolveTargets(BattleField field)
    {
        return _move.Target switch
        {
            MoveTarget.user or MoveTarget.user_or_adjacent_ally or MoveTarget.all_ally => field.GetAllies(User),
            _ => field.GetOpponent(User)
        };
    }

    public bool Equals(AttackAction obj)
    {
        if (obj.Move.Name == this.Move.Name && this.User == obj.User) return true;
        return false;
    }
    
    
}