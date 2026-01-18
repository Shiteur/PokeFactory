using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
abstract class StatusPrototype
{
    public abstract string Name {get;}
    public virtual bool CanAct(Pokemon pokemon) => true;
    public virtual void OnTurnStart(Pokemon pokemon){}
    public virtual void OnTurnEnd(Pokemon pokemon){}
}