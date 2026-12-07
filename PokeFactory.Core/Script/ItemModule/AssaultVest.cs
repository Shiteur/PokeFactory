using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class AssaultVest : IHeldItem
{
    public string Name => "Assault Vest";
    public double mod2=>1.0;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    public IHeldItem Clone() => new AssaultVest();
    public void OnSwitchOut(){}
    public bool ImmunityHazrd() => false;
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}
    public void OnAfterDamage(Pokemon holder, ref int damage){}

    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove)
    {
        if(move.Category== MoveCategory.Status)canMove = false;
    }
    public double ModifyStat(BattleStatsType stat, double value) => stat == BattleStatsType.SpeDefense ? value * 1.5:value;

}