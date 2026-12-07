using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class RemoveHazardsEffect : IMoveEffect
{
    public bool affectAll;
    public RemoveHazardsEffect(bool affectAll)
    {
        this.affectAll = affectAll;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
       
        IEnumerable<SideConditon> Side = affectAll? new[]{field.GetOpposingSide(user),field.GetSideOf(user)}: new[]{field.GetSideOf(user)};
        foreach(SideConditon side in Side)
        {
            side.StealthRock = false;
            side.StickyWeb = false;
            side.Spikes = 0;
            side.ToxicSpikes = 0;
        }
    }
}