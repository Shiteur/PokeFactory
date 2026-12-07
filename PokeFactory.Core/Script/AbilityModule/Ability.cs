using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;
using PokemonGame.StatsModule;
using PokemonGame.BattleModule;

namespace PokemonGame.AbilityModule;
abstract class Ability{
    public string Name {get;}
    public string Description {get;}

    public abstract Ability Clone();

    public Ability(string name, string description){
        Name = name;
        Description = description;
    }

    public virtual double ModifyDamage(Move move , Pokemon attacker, Pokemon target) => 1.0;
    public virtual double ModifyStab(double stab)=>stab;
    public virtual bool PreventStatLowering(BattleStatsType stat) => false;
    public virtual void OnStatusApplied(Pokemon pokemon, StatusPrototype status, Pokemon? source,BattleField field) {}
    public virtual bool PreventStatus(StatusPrototype status) => false;
    public virtual void OnTurnStart(Pokemon pokemon) {}
    public virtual void OnTurnEnd(Pokemon pokemon) {}

    public virtual void OnBeforeDamage(Pokemon holder, Pokemon attacker, Move move, ref int damage){}
    public virtual void OnContact(Pokemon holder, Pokemon attacker, Move move,BattleField field){}
    public virtual void OnTakingDamage(Pokemon holder, Pokemon attacker, Move move){}
    public virtual void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field){}
    public virtual void OnStatLowered(Pokemon holder, BattleStatsType stat){}

}