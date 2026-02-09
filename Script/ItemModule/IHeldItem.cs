using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.ItemModule;
interface IHeldItem
{
    string Name {get;}
    double mod2 {get;}
    IHeldItem Clone();

    void OnTurnEnd(Pokemon holder);
    void OnBeforeDamage(Pokemon holder, ref int damage);
    void OnAfterDamage(Pokemon holder, ref int damage);
   void OnTryApplyStatus(Pokemon holder);
   void OnAddVolatileStatus(Pokemon holder,IVolatileStatus status);
}