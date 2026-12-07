using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.ItemModule;
class ChoiceSpecs : IHeldItem
{
    public string Name => "Choice Specs";
    public double mod2=>1.0;
    public int ModifiTerrainTrun => 0;
    public int ModifiWeatherTrun(IWeatherEffect weather) => 0;
    private Move? _lockedMove;
    public IHeldItem Clone() => new ChoiceSpecs();
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}
    public void OnAfterDamage(Pokemon holder, ref int damage){}

    public void OnBeforeMove(Pokemon holder, Move move, ref bool canMove)
    {
        if(_lockedMove == null) _lockedMove=move;
        else if (_lockedMove != move) canMove=false;
    }
    public bool ImmunityHazrd() => false;
    public void OnSwitchOut()
    {
        _lockedMove =null;
    }
    public double ModifyStat(BattleStatsType stat, double value) => stat == BattleStatsType.SpeAttack ? value * 1.5:value;

}