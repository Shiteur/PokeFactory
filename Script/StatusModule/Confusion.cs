using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.MoveModule;

namespace PokemonGame.StatusModule;
class Confusion : IVolatileStatus
{
    private int confusionTurns;
    private static readonly Random random = new Random();
    public string Name => "Confusion";
    public bool IsFinished => confusionTurns <= 0;
    public Confusion()
    {
        confusionTurns = random.Next(2, 6); // 2 to 5 turns of confusion
    }
    public bool OnBeforeMove(Pokemon pokemon)
    {
        confusionTurns--;
        if (random.Next(100) < 33)
        {
            int damage = (int)Math.Floor(pokemon.MaxPv / 8.0);
            pokemon.TakeDamage(damage);
            Console.WriteLine($"{pokemon.Nickname} is confused and hurt itself in its confusion, losing {damage} HP!");
            return false; 
        }
        return true;
    }
    public void OnMoveLocked(Pokemon pokemon, ref Move move, BattleField field){}
    public void OnTurnEnd(Pokemon pokemon){}
    public void OnApply(Pokemon target, Pokemon? source) 
    {
        Console.WriteLine($"{target.Nickname} became confused!");
    }
    public void OnRemove(Pokemon target, BattleField field){}
}