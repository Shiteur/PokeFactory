using PokemonGame.StatusModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class FocusSash : IConsumableItem
{
    public bool Consumed {get; private set;}
    public string Name => "Focus Sash";
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public double mod2 => 1.0;
    public IHeldItem Clone() =>new FocusSash();

    public void OnBeforeDamage(Pokemon holder, ref int damage)
    {
        if (Consumed) return;
        if(damage >= holder.Pv && holder.Pv == holder.MaxPv)
        {
            damage = holder.Pv-1;
            Consumed = true;
        }
    }
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder){}
    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
}