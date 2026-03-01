using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatusModule;

namespace PokemonGame.MoveModule;
class SolarMoveEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        bool isCharging = user.VolatileStatuses.Any(v => v.Name =="IsCharging");

        bool skipCharge = field.CurrentWeather?.Name == "Harsh Sunlight";

        if(!isCharging && !skipCharge)
        {
            Console.WriteLine($"{user.Nickname} begon chargin power!");
            user.AddVolatileStatus(new Charging(),user,field);
            user.AddVolatileStatus(new MoveLock(move,2,false),user,field);
            return;
        }

        new DamageEffect().Apply(user,targets, move, field);
    }
}