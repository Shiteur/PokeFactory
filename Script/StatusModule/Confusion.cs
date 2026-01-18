using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Confusion
{
    private int confusionTurns;
    public Confusion()
    {
        confusionTurns = new Random().Next(2, 6); // 2 to 5 turns of confusion
    }
    public bool Check(Pokemon pokemon)
    {
        confusionTurns--;
        if (Random.Shared.Next(100) < 33)
        {
            int damage = (int)Math.Floor(pokemon.MaxPv / 8.0);
            pokemon.TakeDamage(damage);
            Console.WriteLine($"{pokemon.Nickname} is confused and hurt itself in its confusion, losing {damage} HP!");
            return false; 
        }
        return true;
    }

    public bool IsOver => confusionTurns <= 0;
    
}