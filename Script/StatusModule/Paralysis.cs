using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Paralysis : StatusPrototype
{
    public override string Name => "Paralysis";
    public override StatusPrototype Clone() => new Paralysis();
    private static readonly Random random = new Random();
    public override bool CanAct(Pokemon pokemon)
    {
        int paralysisChance = random.Next(1, 5); // 25% chance to be unable to act
        if(paralysisChance == 1)
        {
            Console.WriteLine($"{pokemon.Nickname} is paralyzed and can't move!");
            return false;
        }
        return true;
    }
}