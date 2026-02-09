using PokemonGame.StatusModule;
using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
class RawstBerry : IConsumableItem
{
    public string Name => "Rawst Berry";
    public bool Consumed{get; private set;}
    public double mod2 => 1.0;
    public IHeldItem Clone() =>new RawstBerry();
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder)
    {
        if(Consumed)return;
        if(holder.CurrentStatus != null && holder.CurrentStatus.Name == "Burn"){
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
        if(holder.CurrentStatus != null && holder.CurrentStatus.Name == "Burn"){
            holder.CureStatus();
            Consumed=true;
        }
    }
}