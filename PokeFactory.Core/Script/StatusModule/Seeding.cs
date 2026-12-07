using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.MoveModule;

namespace PokemonGame.StatusModule;
class Seeding : IVolatileStatus
{
    public string Name => "Seeding";
    private Pokemon? source;

    public void OnApply(Pokemon target, Pokemon? source)
    {
        this.source = source;
        Console.WriteLine($"{target.Nickname} was seeded !");
        IsFinished = false;
    }
    public void OnRemove(Pokemon pokemon,  BattleField field)
    {
        Console.WriteLine($"{pokemon.Nickname} is freed from Leech Seed!");
    }
    public void OnMoveLocked(Pokemon pokemon, ref Move move, BattleField field){}

    public bool OnBeforeMove(Pokemon pokemon) => true;
    public void OnTurnEnd(Pokemon pokemon)
    {
        if(source == null || source.Pv <= 0)
        {
            IsFinished = true;
            return;
        }

        int damage = pokemon.MaxPv/8;
        pokemon.TakeDamage(damage);
        source.Heal(damage);
        Console.WriteLine($"{pokemon.Nickname} is drained by Leech Seed!");
    }

    public bool IsFinished {get; private set;}
}