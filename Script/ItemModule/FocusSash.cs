using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
class FocusSash : IHeldItem
{
    private bool used = false;
    public string Name => "Focus Sash";
    public double mod2 => 1;

    public void OnBeforeDamage(Pokemon holder, ref int damage)
    {
        if (used) return;
        if(damage >= holder.Pv && holder.Pv == holder.MaxPv)
        {
            damage = holder.Pv-1;
            used = true;
        }
    }
    public void OnAfterDamage(Pokemon holder, ref int damage){}
    public void OnTurnEnd(Pokemon holder){}
}