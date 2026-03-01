using PokemonGame.StatusModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class LumBerry : IConsumableItem
{
    public string Name => "Lum Berry";
    public bool Consumed{get; private set;}
    public double mod2 => 1.0;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() =>new LumBerry();
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnTurnEnd(Pokemon holder)
    {
        if(Consumed)return;
        if(holder.CurrentStatus != null){
            holder.CureStatus();
            Consumed=true;
            return;
        }
        foreach(var v in holder.VolatileStatuses)
        {
            if (v.Name == "Confusion")
            {
                holder.VolatileStatuses.Remove(v);
                Consumed=true;
                return;
            }
        }
    }
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status)
    {
        if(Consumed)return;
        if(status.Name == "Confusion"){
            Consumed=true;
            holder.VolatileStatuses.Remove(status);
        }
        
    }
    public void OnTryApplyStatus(Pokemon holder)
    {
        if(Consumed)return;
        if(holder.CurrentStatus != null){
            holder.CureStatus();
            Consumed=true;
        }
    }
}