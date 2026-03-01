using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.MoveModule;

namespace PokemonGame.StatusModule;
interface IVolatileStatus
{
    string Name { get; }
    bool IsFinished { get; }
    bool OnBeforeMove(Pokemon pokemon);
    void OnMoveLocked(Pokemon pokemon, ref Move move, BattleField field);
    void OnTurnEnd(Pokemon pokemon);
    void OnApply(Pokemon target, Pokemon? source);
    void OnRemove(Pokemon target, BattleField field);
}