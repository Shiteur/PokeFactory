using PokemonGame.CoreModule;
using PokemonGame.MoveModule;

namespace PokemonGame.AbilityModule;
class Torrent : Ability
{
    public Torrent() : base("Torrent", "Powers up Water-type moves when the Pokémon is in trouble."){}

    public override Ability Clone() => new Torrent();

    public override double ModifyDamage(Move move , Pokemon attacker, Pokemon target)
    {
        foreach(var moveType in move.Type)
        {
            if(moveType == PokemonType.Water)
            {
                return attacker.Pv <= attacker.MaxPv / 3 ? 1.5 : 1.0;
            }
        }
        return 1.0;
    }
}