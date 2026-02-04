using System.Reflection.Metadata;
using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
abstract class StatusPrototype
{
    public abstract string Name {get;}
    public abstract StatusPrototype Clone();

    public virtual bool IsDamagingOverTime => false;
    public virtual bool ReducesPhysicalDamage => false;
    public virtual bool  CanPreventAction => false;
    public virtual bool ReducesSpeed => false;
    public virtual int StrategicValue => 1;

    public virtual bool CanAct(Pokemon pokemon) => true;
    public virtual void OnTurnStart(Pokemon pokemon){}
    public virtual void OnTurnEnd(Pokemon pokemon){}
    public virtual bool IsFinished => false;
    public virtual bool CanBeCured => true;

    public virtual bool isSynchronizable => true;

    public virtual bool CanReplace(StatusPrototype? currentStatus) => currentStatus == null;

    public virtual void OnApply(Pokemon pokemon){}
    public virtual void OnRemove(Pokemon pokemon){}
    public virtual void OnSwitchIn(Pokemon pokemon){}
}