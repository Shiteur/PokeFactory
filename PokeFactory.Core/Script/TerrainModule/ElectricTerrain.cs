using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.TerrainModule;
class ElectricTerrain : ITerrainEffect
{
    public string Name => "Electric Terrain";

    public double ModifyDamage(Move move, Pokemon attacker, Pokemon defender)
    {
        if(attacker.IsFlying()) return 1.0;
        if(move.Type.Contains(PokemonType.Electric)) return 1.3;
        return 1.0;
    }
    public bool PreventStatus(Pokemon target, StatusPrototype status)
    {
        if(target.IsFlying()) return false;
        return status is Sleep;
    }
    public bool PreventVolatileStatus(Pokemon target, IVolatileStatus status)=>false;
    public void OnStart(BattleField field) => Console.WriteLine("Electricity surged through the battlefild!");
    public void OnEnd(BattleField filed) => Console.WriteLine("The electric terrain disappeared.");
    public bool IsPriorityBlocked(Move move, Pokemon attacker) => false;
}