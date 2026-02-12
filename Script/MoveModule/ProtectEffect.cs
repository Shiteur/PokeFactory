using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.MoveModule;
class ProtectEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        if(!user.VolatileStatuses.Any(v => v.Name == "HasProtected"))
        user.AddVolatileStatus(new Protected(),user,field);
        else Console.WriteLine($"{user.Nickname} try to protect but it's failed!");
    }
}