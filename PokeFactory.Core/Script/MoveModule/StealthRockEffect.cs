using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class StealthRockEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field){
        SideConditon enemySide = field.GetOpposingSide(user);

        if (enemySide.StealthRock)
        {
            Console.WriteLine($"But it failed!");
            return;
        }
        enemySide.StealthRock=true;
        Console.WriteLine($"Pointed stones float around the {field.GetController(field.GetTeamOf(targets.First())).Name} team!");
    }
}