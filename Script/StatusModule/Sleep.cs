using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Sleep : StatusPrototype
{
    public override string Name => "Sleep";
    public int sleepTurns {get; private set;}
    public Sleep(int turns)
    {
       sleepTurns = turns;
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
    public void ReduceDuration(double factor)
    {
        sleepTurns = Math.Max(1, (int)Math.Ceiling(sleepTurns * factor));
    }
}