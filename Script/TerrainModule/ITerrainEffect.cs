using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.TerrainModule;
interface ITerrainEffect
{
    string Name{get;}
    void OnStart(BattleField field);
    void OnEnd(BattleField field);
    double ModifyDamage(Move move, Pokemon attacker, Pokemon defender);
    bool PreventStatus(Pokemon target, StatusPrototype status);
    bool PreventVolatileStatus(Pokemon target, IVolatileStatus status);
    bool IsPriorityBlocked(Move move, Pokemon attacker);
}