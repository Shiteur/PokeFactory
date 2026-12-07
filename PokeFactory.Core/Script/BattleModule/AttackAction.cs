using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.FightModule;
using PokemonGame.StatusModule;

namespace PokemonGame.BattleModule;
class AttackAction : BattleAction
{
    private Move _move;
    public Move AttackMove =>_move;

    public AttackAction(Pokemon user, Move move) : base(user, move.Priority,move)
    {
        _move=move;
    }

    public override void Execute(BattleField field)
    {
        if(User.Pv <= 0)return; //A dead pokemon can't attack

        IEnumerable<Pokemon> targets = ResolveTargets(field);

        var lockStatus = User.VolatileStatuses.OfType<MoveLock>().FirstOrDefault();

        Console.WriteLine($"{User.Nickname} used {_move.Name}!");
        if(lockStatus == null || lockStatus.IsFirstTrun)
        _move.UsePP();

        List<Pokemon> AffectedTarget = new List<Pokemon>{};
        foreach (Pokemon target in targets.ToList())
        {
            if(User != target && target.VolatileStatuses.Any(v => v.Name == "Protected"))
            {
                Console.WriteLine($"{User.Nickname} try to use {_move.Name} but {target.Nickname} is protected!");
                continue;
            }
            if(field.CurrentTerrain != null && field.CurrentTerrain.IsPriorityBlocked(_move, User))
            {
                Console.WriteLine($"{User.Nickname} try to use {_move.Name} but the field block the move!");
                continue;
            }
            if(!DamageCalculator.Miss(_move,User,target, field))
            {
                AffectedTarget.Add(target);
            }
                
        }
        
        Console.WriteLine($"{AffectedTarget.Count()}");
        if( AffectedTarget.Any())//Prevent null list
        {
            foreach(IMoveEffect effect in _move.Effects){
                effect.Apply(User,AffectedTarget,_move, field);
            }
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
        if (obj.Move?.Name == this.Move?.Name && this.User == obj.User) return true;
        return false;
    }
    
    
}