using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
class GrowthEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        int attackAmount = 1;
        int speAttackAmount = 1;
        if(field.CurrentWeather != null) field.CurrentWeather.ModifyStatBoostMove(move,ref attackAmount, ref speAttackAmount);
        user.BattleStats.ChangeStage(StatsModule.BattleStatsType.Attack,attackAmount);
        user.BattleStats.ChangeStage(StatsModule.BattleStatsType.SpeAttack,speAttackAmount);
    }
}