using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;

class RoughSkin : Ability
{
    public RoughSkin() : base("Rough Skin","The Pokémon's rough damages attackers that make direct contact with it."){}

    public override Ability Clone() => new RoughSkin();

    public override void OnContact(Pokemon holder, Pokemon attacker, Move move)
    {
        if(!move.MakesContact) return;

        int recoil = attacker.MaxPv/8;
        attacker.TakeDamage(recoil);
    }
}