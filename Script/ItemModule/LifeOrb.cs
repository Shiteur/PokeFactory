using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.ItemModule;
class LifeOrb : IHeldItem
{
    public string Name => "Life Orb";
    public double mod2 => 1.3;
    public IHeldItem Clone() =>new LifeOrb();
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnBeforeDamage(Pokemon holder, ref int damage){}
    public void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status){}
    public void OnTryApplyStatus(Pokemon holder){}

    public void OnTurnEnd(Pokemon holder)
    {
        holder.TakeDamage(holder.MaxPv /10);
    }
}