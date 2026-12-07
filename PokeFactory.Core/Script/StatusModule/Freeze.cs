using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Freeze : StatusPrototype
{
    public override string Name => "Freeze";
    public override StatusPrototype Clone() => new Freeze();

    private static readonly Random random = new Random();
    private bool thawed = false;
    public override bool isSynchronizable => false;
    public override void OnTurnStart(Pokemon pokemon)
    {
        if(random.Next(100) < 20)
        {
            thawed = true;
            Console.WriteLine($"{pokemon.Nickname} thawed out!");
        }
    }
    public override bool CanAct(Pokemon pokemon)
    {
        if (thawed) return true;
        Console.WriteLine($"{pokemon.Nickname} is frozen solid and can't move!");
        return false;
    }
    public override bool IsFinished => thawed;
}