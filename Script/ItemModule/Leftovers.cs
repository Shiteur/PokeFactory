using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class Leftovers : IHeldItem
{
    public string Name => "Leftovers";
    public double mod2 => 1;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() =>new Leftovers();
    public void OnTurnEnd(Pokemon holder)
    {
        int heal = holder.MaxPv / 16;
        holder.Heal(heal);
    }
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
}