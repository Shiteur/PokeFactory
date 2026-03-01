using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class LifeOrb : IHeldItem
{
    public string Name => "Life Orb";
    public double mod2 => 1.3;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() =>new LifeOrb();
    public void OnAfterDamage(Pokemon holder, ref int damage)
    {
        if(damage !=0)
        holder.TakeDamage(holder.MaxPv /10);
    }
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
    public void OnTryApplyStatus(Pokemon holder){}public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove){}
    public double ModifyStat(BattleStatsType stat, double value) => value;
    public void OnTurnEnd(Pokemon holder){}
}