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

        Register(new PokemonSet("Charmander Set Training", 
        PokemonSpeciesDatabase.Get("Charmander"),
        25,
        "Modest",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(4,0,0,252,0,252),
        "Blaze",
        new[]{"Dragon Breath","Flamethrower","Rest","Will-O-Wisp"},
        true,
        "Lum Berry",
        "Fire"));

        Register(new PokemonSet("Squirtle Set Training", 
        PokemonSpeciesDatabase.Get("Squirtle"),
        25,
        "Modest",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(4,0,0,252,0,252),
        "Torrent",
        new[]{"Surf","Ice Beam","Aqua Jet","Shell Smash"},
        true,
        "Life Orb",
        "Ninja Tortle"));

        Register(new PokemonSet("Pidgey Set Training", 
        PokemonSpeciesDatabase.Get("Pidgey"),
        25,
        "Adamant",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(4,252,0,0,0,252),
        "Keen Eye",
        new[]{"Brave Bird","Headbutt","Quick Attack","Aerial Ace"},
        true,
        "Choice Band",
        "Flappy Bird"));

        Register(new PokemonSet("Geodude Set Training", 
        PokemonSpeciesDatabase.Get("Geodude"),
        25,
        "Impish",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(252,252,4,0,0,0),
        "Sturdy",
        new[]{"Earthquake","Stone Edge","Body Slam","Thunder Punch"},
        true,
        "Assault Vest",
        "Hard Rock"));

        Register(new PokemonSet("Yanma Set Training", 
        PokemonSpeciesDatabase.Get("Yanma"),
        25,
        "Modest",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(54,0,0,252,0,202),
        "Speed Boost",
        new[]{"Bug Buzz","Air Slash","Psychic","U-Turn"},
        true,
        "Focus Sash",
        "Sonic the Bug"));

        Register(new PokemonSet("Hippopotas Set Training",
        PokemonSpeciesDatabase.Get("Hippopotas"),
        25,
        "Careful",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(252, 0, 104, 152, 0, 0),
        "Sand Stream",
        new[] { "Earthquake", "Roar", "Stealth Rock", "Thunder Fang" },
        true,
        "Smooth Rock",
        "Toxic Hazards"));

        Register(new PokemonSet("Grookey Set Training",
        PokemonSpeciesDatabase.Get("Grookey"),
        25,
        "Adamant",
        StatGenerator.PerfectIVs(),
        StatGenerator.CustomBlockEVs(252, 252, 0, 0, 0, 4),
        "Grassy Surge",
        new[] { "Fake Out", "U-Turn", "Wood Hammer", "Leech Seed" },
        true,
        "Terrain Extender",
        "Weedtempo"));
    }

    private static void Register(PokemonSet pokemonSet)
    {
        if(_sets.Any(p => p.Name == pokemonSet.Name)) throw new Exception($"PokemonSet {pokemonSet.Name} already registered");

        _sets.Add(pokemonSet);
    }

    public static PokemonSet GetRodom() => _sets[Random.Shared.Next(_sets.Count)];

    public static PokemonSet Get(string name)
    {
        if(!_sets.Any(p => p.Name == name)) throw new Exception($"PokemonSet {name} not found!");
        foreach(var s in _sets)
        {
            if(s.Name == name) return s;
        }
        return GetRodom();
    }
}