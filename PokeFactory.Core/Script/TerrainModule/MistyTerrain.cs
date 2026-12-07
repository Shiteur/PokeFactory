using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.BattleModule;
using PokemonGame.StatusModule;

namespace PokemonGame.TerrainModule;
class MistyTerrain : ITerrainEffect
{
    public string Name => "Misty Terrain";
    public double ModifyDamage(Move move, Pokemon attacker, Pokemon defender)
    {
        if(attacker.IsFlying()) return 1.0;
        if(move.Type.Contains(PokemonType.Dragon)) return 0.5;
        return 1.0;
    }
    public bool IsPriorityBlocked(Move move, Pokemon attacker) => false;
    public bool PreventStatus(Pokemon target, StatusPrototype status)
    {
        if(target.IsFlying()) return false;
        return true;
    }
    public bool PreventVolatileStatus(Pokemon target, IVolatileStatus status){
        if(target.IsFlying()) return false;
        return status is Confusion;
    }
    public void OnStart(BattleField field) => Console.WriteLine("Misty power surged through the battlefild!");
    public void OnEnd(BattleField field) =>  Console.WriteLine("The misty terrain disappeared.");
}