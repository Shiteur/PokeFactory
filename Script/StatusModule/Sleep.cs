using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Sleep : StatusPrototype
{
    public override string Name => "Sleep";
    private int sleepTurns;
    public Sleep(Move move, Pokemon pokemon)
    {
        if (move.Name == "Rest" && pokemon.CurrentAbility.Name == "Early Bird")
            sleepTurns = 1; // Early Bird halves sleep duration when using Rest
        else if (move.Name == "Rest")
            sleepTurns = 2; // Rest causes 2 turns of sleep
        else if (pokemon.CurrentAbility.Name == "Early Bird")
            sleepTurns = new Random().Next(1, 4); // 1 to 3 turns of sleep
        else 
            sleepTurns = new Random().Next(1, 7); // 1 to 6 turns of sleep
    }
    public override bool CanAct(Pokemon pokemon)
    {
        if (sleepTurns > 0)
        {
            Console.WriteLine($"{pokemon.Nickname} is asleep and can't move!");
            return false;
        }
        Console.WriteLine($"{pokemon.Nickname} woke up!");
        return true;
    }
    public override void OnTurnEnd(Pokemon pokemon)
    {
        if (sleepTurns > 0)
            sleepTurns--;
    }
}