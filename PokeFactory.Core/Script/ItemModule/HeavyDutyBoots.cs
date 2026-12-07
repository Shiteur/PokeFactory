using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.StatsModule;
using PokemonGame.MoveModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class HeavyDutyBoots : IHeldItem
{
    public string Name => "Heavy-Duty Boots";
    public double mod2 => 1.0;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() =>new HeavyDutyBoots();
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => true;
    public void OnTryApplyStatus(Pokemon holder){}
    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnTurnEnd(Pokemon holder){}
}