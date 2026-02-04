using PokemonGame.CoreModule;
using PokemonGame.StatusModule;
using PokemonGame.MoveModule;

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
    public virtual void OnStatusApplied(Pokemon pokemon, StatusPrototype status, Pokemon? source) {}
    public virtual bool PreventStatus(StatusPrototype status) => false;
    public virtual void OnTurnStart(Pokemon pokemon) {}
    public virtual void OnTurnEnd(Pokemon pokemon) {}

    public virtual void OnBeforeDamage(Pokemon holder, Pokemon attacker, Move move, ref int damage){}
    public virtual void OnContact(Pokemon holder, Pokemon attacker, Move move){}

}