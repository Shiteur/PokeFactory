using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
interface IHeldItem
{
    string Name {get;}
    double mod2 {get;}
    int ModifiTerrainTrun {get;}
    int ModifiWeatherTrun(IWeatherEffect weather);
    IHeldItem Clone();

    void OnTurnEnd(Pokemon holder);
    void OnSwitchOut();
    bool ImmunityHazrd();
    void OnBeforeDamage(Pokemon holder, ref int damage);
    void OnAfterDamage(Pokemon holder, ref int damage);
   void OnTryApplyStatus(Pokemon holder);
   void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status);
   void OnBeforeMove(Pokemon holder, Move move, ref bool canMove);
   double ModifyStat(BattleStatsType stat, double value);
}