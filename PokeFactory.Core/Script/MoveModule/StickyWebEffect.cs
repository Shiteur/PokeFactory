using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class StickyWebEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        SideConditon enemySide = field.GetOpposingSide(user);

        if (enemySide.StickyWeb)
        {
            Journal.Log($"But it failed!");
            return;
        }
        enemySide.StickyWeb=true;
        Journal.Log($"Sticky web was laid out around the {field.GetController(field.GetTeamOf(targets.First())).Name} team!");
    }
}