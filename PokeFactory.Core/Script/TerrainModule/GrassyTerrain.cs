using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.TerrainModule;
class GrassyTerrain : ITerrainEffect
{
    public string Name => "Grassy Terrain";

    public void OnStart(BattleField field) => Console.WriteLine("Grass grew to cover the battlefield!");

    public void OnEnd(BattleField field) =>  Console.WriteLine("The grassy terrain disappeared.");

    public double ModifyDamage(Move move,Pokemon attacker, Pokemon defender)
    {
        if(attacker.IsFlying()) return 1.0;
        if(move.Type.Contains(PokemonType.Grass)) return 1.3;
        if(move.Name == "Earthquake" || move.Name=="Bulldoze") return 0.5;
        return 1.0;
    }
    public bool PreventStatus(Pokemon target, StatusPrototype status) => false;
    public bool PreventVolatileStatus(Pokemon target, IVolatileStatus status)=>false;
    public bool IsPriorityBlocked(Move move, Pokemon attacker) => false;
}