using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class StealthRockEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field){
        SideConditon enemySide = field.GetOpposingSide(user);

        if (enemySide.StealthRock)
        {
            Journal.Log($"But it failed!");
            return;
        }
        enemySide.StealthRock=true;
        Journal.Log($"Pointed stones float around the {field.GetController(field.GetTeamOf(targets.First())).Name} team!");
    }
}