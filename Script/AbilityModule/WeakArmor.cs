using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.BattleModule;

namespace PokemonGame.AbilityModule;
class WeakArmor : Ability
{
    public WeakArmor() : base("Weak Armor","The Pokémon's Defense stat is lowered when it takes damage from physical moves, but its Speed stat is sharply boosted."){}
    public override Ability Clone() => new WeakArmor();
    public override void OnContact(Pokemon holder, Pokemon attacker, Move move,BattleField field)
    {
        if (move.Category == MoveCategory.Physical)
        {
            holder.BattleStats.ChangeStage(BattleStatsType.Defense, -1);
            holder.BattleStats.ChangeStage(BattleStatsType.Speed, 2);
        }
    }
}