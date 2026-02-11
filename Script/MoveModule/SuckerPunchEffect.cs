using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.FightModule;

namespace PokemonGame.MoveModule;
class SuckerPunchEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move,BattleField field)
    {
        Pokemon target = targets.First();

        if (target.SelectMove == null || target.SelectMove.Category == MoveCategory.Status)
        {
            Console.WriteLine("But it failed!");
            return;
        }

        new DamageEffect().Apply(user,targets, move,field);
    }
}