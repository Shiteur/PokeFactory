using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class SitrusBerry : IConsumableItem
{
    public string Name => "Sitrus Berry";
    public bool Consumed {get; private set;}
    public double mod2 => 1.0;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() =>new SitrusBerry();
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnTurnEnd(Pokemon holder){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}

    public void OnAfterDamage(Pokemon holder, ref int damage)
    {
        if(Consumed)return;
        if(holder.Pv <= holder.MaxPv / 2)
        {
            holder.Heal(holder.MaxPv / 4);
            Consumed=true;
        }
    }
}