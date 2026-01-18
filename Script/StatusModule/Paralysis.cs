using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Paralysis : StatusPrototype
{
    public override string Name => "Paralysis";
    public override bool CanAct(Pokemon pokemon)
    {
        int paralysisChance = new Random().Next(1, 5); // 25% chance to be unable to act
        if(paralysisChance == 1)
        {
            Console.WriteLine($"{pokemon.Nickname} is paralyzed and can't move!");
            return false;
        }
        return true;
    }
}