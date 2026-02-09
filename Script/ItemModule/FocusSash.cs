using PokemonGame.StatusModule;
using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
class FocusSash : IConsumableItem
{
    public bool Consumed {get; private set;}
    public string Name => "Focus Sash";
    public double mod2 => 1.0;
    public IHeldItem Clone() =>new FocusSash();

    public void OnBeforeDamage(Pokemon holder, ref int damage)
    {
        if (Consumed) return;
        if(damage >= holder.Pv && holder.Pv == holder.MaxPv)
        {
            damage = holder.Pv-1;
            Consumed = true;
        }
    }
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder){}
}