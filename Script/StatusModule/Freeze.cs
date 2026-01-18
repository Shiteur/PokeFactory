using PokemonGame.CoreModule;

namespace PokemonGame.StatusModule;
class Freeze : StatusPrototype
{
    public override string Name => "Freeze";
    public override bool CanAct(Pokemon pokemon)
    {
        int thawChance = new Random().Next(1, 6); // 20% chance to thaw
        if(thawChance == 1)
        {
            Console.WriteLine($"{pokemon.Nickname} thawed out!");
            return true;
        }
        Console.WriteLine($"{pokemon.Nickname} is frozen solid and can't move!");
        return false;
    }
}