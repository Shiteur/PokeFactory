using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
class LIfeOrb : IHeldItem
{
    public string Name => "Life Orb";
    public double mod2 => 1.3;
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnBeforeDamage(Pokemon holder, ref int damage){}

    public void OnTurnEnd(Pokemon holder)
    {
        holder.TakeDamage(holder.MaxPv /10);
    }
}