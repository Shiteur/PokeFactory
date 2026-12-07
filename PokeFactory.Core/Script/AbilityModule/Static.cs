using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;
using PokemonGame.BattleModule;

namespace PokemonGame.AbilityModule;
class Static : Ability
{
    public Static() : base("Static","The Pokémon is charge with electricity and may paralyze attackers that make direct contact with it."){}

    public override Ability Clone() => new Static();

    public override void OnContact(Pokemon holder, Pokemon attacker, Move move,BattleField field)
    {
        if(!move.MakesContact) return;
        if(Random.Shared.Next(100) < 30) attacker.TryApplyStatus(new Paralysis(),field);
    }
}