using PokemonGame.StatusModule;
using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
class AspearBerry : IConsumableItem
{
    public string Name => "Aspear Berry";
    public bool Consumed{get; private set;}
    public double mod2 => 1.0;
    public IHeldItem Clone() =>new AspearBerry();
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder)
    {
        if(Consumed)return;
        if(holder.CurrentStatus != null && holder.CurrentStatus.Name == "Freeze"){
            holder.CureStatus();
            Consumed=true;
            return;
        }
    }
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder)
    {
        if(Consumed)return;
        if(holder.CurrentStatus != null && holder.CurrentStatus.Name == "Freeze"){
            holder.CureStatus();
            Consumed=true;
        }
    }
}