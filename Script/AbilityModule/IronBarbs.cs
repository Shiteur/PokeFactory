using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.BattleModule;

namespace PokemonGame.AbilityModule;

class IronBarbs : Ability
{
    public IronBarbs() : base("Iron Barbs","The Pokémon's iron barbs damages attackers if it makes direct contact."){}

    public override Ability Clone() => new IronBarbs();

    public override void OnContact(Pokemon holder, Pokemon attacker, Move move,BattleField field)
    {
        if(!move.MakesContact) return;

        int recoil = attacker.MaxPv/8;
        attacker.TakeDamage(recoil);
    }
}