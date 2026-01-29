using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
interface IVolatileStatus
{
    string Name { get; }
    bool IsFinished { get; }
    bool OnBeforeMove(Pokemon pokemon);
    void OnTurnEnd(Pokemon pokemon);
    void OnApply(Pokemon target, Pokemon? source);
    void OnRemove(Pokemon target);
}