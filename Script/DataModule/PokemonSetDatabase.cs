using PokemonGame.CoreModule;
using PokemonGame.ItemModule;

namespace PokemonGame.DataModule;
static class PokemonSetDatabase
{
    static readonly List<PokemonSet> _sets =new();

    static PokemonSetDatabase()
    {
        Register(new PokemonSet("Bulbasure Set Training", 
        PokemonSpeciesDatabase.Get("Bulbasaur"),
        25,
        "Bold",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(252,0,252,0,4,0),
        "Overgrow",
        new[]{"Toxic","Giga Drain","Sludge Bomb","Leech Seed"},
        true,
        "Leftovers",
        "Bulbi"));
    }

    private static void Register(PokemonSet pokemonSet)
    {
        if(_sets.Any(p => p.Name == pokemonSet.Name)) throw new Exception($"PokemonSet {pokemonSet.Name} already registered");

        _sets.Add(pokemonSet);
    }

    public static PokemonSet GetRodom() => _sets[Random.Shared.Next(_sets.Count)];
}