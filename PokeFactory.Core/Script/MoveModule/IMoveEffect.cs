using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;
interface IMoveEffect
{
    void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field);
}