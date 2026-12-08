using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class ToxicSpikesEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        SideConditon enemySide = field.GetOpposingSide(user);
        if (enemySide.ToxicSpikes >= 2)
        {
            Journal.Log($"But it failed!");
            return;
        }
        enemySide.ToxicSpikes++;
        Journal.Log($"Poison spikes were scattered around the {field.GetController(field.GetTeamOf(targets.First())).Name} team!");
    }
}