using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.BattleModule;
using PokemonGame.StatusModule;

namespace PokemonGame.TerrainModule;
class PsychicTerrain : ITerrainEffect
{
    public string Name => "Psychic Terrain";
    public double ModifyDamage(Move move, Pokemon attacker, Pokemon defender)
    {
        if(attacker.IsFlying()) return 1.0;
        if(move.Type.Contains(PokemonType.Psychic)) return 1.3;
        return 1.0;
    }
    public bool IsPriorityBlocked(Move move, Pokemon attacker)
    {
        if(!attacker.IsFlying()) return move.Priority > 0;
        return false;
    }
    public bool PreventStatus(Pokemon target, StatusPrototype status) => false;
    public bool PreventVolatileStatus(Pokemon target, IVolatileStatus status)=>false;
    public void OnStart(BattleField field) => Console.WriteLine("Psychic power surged through the battlefild!");
    public void OnEnd(BattleField field) =>  Console.WriteLine("The psychic terrain disappeared.");
}