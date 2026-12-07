using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Sleep : StatusPrototype
{
    public override string Name => "Sleep";
    public override StatusPrototype Clone() => new Sleep(sleepTurns);
    private int sleepTurns;
    public Sleep(int turns)
    {
       sleepTurns = turns;
    }
    public override void OnTurnStart(Pokemon pokemon)
    {
        if (sleepTurns > 0)
        {
            Console.WriteLine($"{pokemon.Nickname} is asleep and can't move!");
            
        }
        Console.WriteLine($"{pokemon.Nickname} woke up!");
    }
    public override bool CanAct(Pokemon pokemon) => sleepTurns <= 0;
    public override bool isSynchronizable => false;
    public override void OnTurnEnd(Pokemon pokemon)
    {
        sleepTurns--;
    }
    public override bool IsFinished => sleepTurns <= 0;

    public override bool CanReplace(StatusPrototype? currentStatus) => true;
    public void ReduceDuration(double factor)
    {
        sleepTurns = Math.Max(2, (int)Math.Ceiling(sleepTurns * factor));
    }
}