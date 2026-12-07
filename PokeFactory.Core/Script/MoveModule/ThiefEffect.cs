using System.Reflection.Metadata;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class ThiefEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        Pokemon target = targets.First();
        new DamageEffect().Apply(user,targets,move,field);

        if(user.HeldItem==null && target.HeldItem != null)
        {
            Console.WriteLine($"{user.Nickname} stole {target.Nickname}!");
            user.HeldItem= target.HeldItem;
            target.HeldItem=null;
        }
    }
}