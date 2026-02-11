using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.FightModule;
class StatusEffect : IMoveEffect
{
    public Func<StatusPrototype> StatusFactory {get;}
    public int Luck {get;}


    public StatusEffect(Func<StatusPrototype> statusFactory, int luck = 100)
    {
        StatusFactory = statusFactory;
        Luck = luck;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        foreach (var target in targets)
        {
            if( Random.Shared.Next(100) < Luck)
            {
                var status = StatusFactory();
                target.TryApplyStatus(StatusFactory(),field, source: user);
            }
        }
    }
}