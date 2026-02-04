using PokemonGame.CoreModule;

namespace PokemonGame.ItemModule;
interface IHeldItem
{
    string Name {get;}
    double mod2 {get;}

    void OnTurnEnd(Pokemon holder);
    void OnBeforeDamage(Pokemon holder, ref int damage);
    void OnAfterDamage(Pokemon holder, ref int damage);
}