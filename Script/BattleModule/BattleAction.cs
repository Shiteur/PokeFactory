using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.BattleModule;
abstract class BattleAction
{
    public Pokemon User{get;}
    public int Priority{get;}
    public Move? Move{get;}

    public BattleAction(Pokemon user, int priority, Move? move)
    {
        User=user;
        Priority=priority;
        Move=move;
    }

    public abstract void Execute(BattleField field);
}