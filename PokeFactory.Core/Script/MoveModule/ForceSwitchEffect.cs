using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class ForceSwitchEffect : IMoveEffect
{
    private static readonly Random random = new();
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        var target = targets.First();

        if(target.Pv <= 0) return;

        var team = field.GetTeamOf(target);
        if(!team.HasAlivePokemonExcept(target)) return;

        field.EnqueuePostMoveActions(() =>
        {
            var pokemons = team.GetAliveExcept(target).ToList();
            var newActive = pokemons[random.Next(pokemons.Count)];

            Console.WriteLine($"{target.Nickname} was forced out!");
            team.Switch(newActive,field.GetOpponent(user).First(), field);
            Console.WriteLine($"{newActive.Nickname} entered the battle!");
        });

    }
}