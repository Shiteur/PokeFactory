using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class SpikesEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        SideConditon enemySide = field.GetOpposingSide(user);
        if (enemySide.Spikes >= 3)
        {
            Console.WriteLine($"But it failed!");
            return;
        }
        enemySide.Spikes++;
        Console.WriteLine($"Spikes were scattered around the {field.GetController(field.GetTeamOf(targets.First())).Name} team!");
    }
}