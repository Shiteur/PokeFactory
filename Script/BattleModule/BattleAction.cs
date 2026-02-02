using PokemonGame.CoreModule;

namespace PokemonGame.BattleModule;
abstract class BattleAction
{
    public Pokemon User{get;}
    public int Priority{get;}

    public BattleAction(Pokemon user, int priority)
    {
        User=user;
        Priority=priority;
    }

    public abstract void Execute(BattleField field);
}