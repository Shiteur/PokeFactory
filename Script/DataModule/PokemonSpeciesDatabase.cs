using PokemonGame.CoreModule;
using PokemonGame.AbilityModule;
using PokemonGame.MoveModule;

namespace PokemonGame.DataModule;
static class PokemonSpeciesDatabase
{
    private static readonly Dictionary<string, PokemonSpecies> _species = new();

    static PokemonSpeciesDatabase()
    {
        Register(new PokemonSpecies(
            "Bulbasaur",
            PokemonType.Grass,
            PokemonType.Poison,
            45, 
            49,
            49,
            65,
            65,
            45,
            new List<Ability> {AbilityDatabase.Get("Overgrow")},
            new List<Move> {
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Growl"),MoveDatabase.Get("Growth"),MoveDatabase.Get("Vine Whip"), 
                MoveDatabase.Get("Leech Seed"),MoveDatabase.Get("Razor Leaf"),MoveDatabase.Get("Synthesis"),MoveDatabase.Get("Giga Drain"),
                MoveDatabase.Get("Energy Ball"),MoveDatabase.Get("Seed Bomb"),MoveDatabase.Get("Solar Beam"),MoveDatabase.Get("Toxic"), 
                MoveDatabase.Get("Acid Spray"),MoveDatabase.Get("Sludge Bomb"),MoveDatabase.Get("Body Slam"),MoveDatabase.Get("Swords Dance"),
                MoveDatabase.Get("Rest") 
            }
        ));

        Register(new PokemonSpecies(
            "Charmander",
            PokemonType.Fire,
            PokemonType.None,
            39,
            52,
            43,
            60,
            50,
            65,
            new List<Ability> { AbilityDatabase.Get("Blaze") },
            new List<Move> { 
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Growl"), MoveDatabase.Get("Ember"), MoveDatabase.Get("Smokescreen"),
                MoveDatabase.Get("Will-O-Wisp"),MoveDatabase.Get("Flamethrower"),MoveDatabase.Get("Dragon Dance"),MoveDatabase.Get("Swords Dance"),
                MoveDatabase.Get("Breaking Swip"),MoveDatabase.Get("Fire Fang"),MoveDatabase.Get("Fire Punch"),MoveDatabase.Get("Thunder Punch"),
                MoveDatabase.Get("Crunch"),MoveDatabase.Get("Dragon Breath"),MoveDatabase.Get("Dargon Tail"),MoveDatabase.Get("Body Slam"),
                MoveDatabase.Get("Rest") 
            }
        ));

        Register(new PokemonSpecies(
            "Squirtle",
            PokemonType.Water,
            PokemonType.None,
            44,
            48,
            65,
            50,
            64,
            43,
            new List<Ability> { AbilityDatabase.Get("Torrent")  },
            new List<Move> { 
                MoveDatabase.Get("Tackle"), MoveDatabase.Get("Tail Whip"), MoveDatabase.Get("Water Gun"),MoveDatabase.Get("Withdrow"), 
                MoveDatabase.Get("Rapid Spin"),MoveDatabase.Get("Bite"),MoveDatabase.Get("Aqua Jet"),MoveDatabase.Get("Water Pulse"),
                MoveDatabase.Get("Aqua Tail"),MoveDatabase.Get("Hydro Pump"),MoveDatabase.Get("Surf"),MoveDatabase.Get("Flip Turn"),
                MoveDatabase.Get("Shell Smash"),MoveDatabase.Get("Ice Beam"),MoveDatabase.Get("Blizzard"),MoveDatabase.Get("Mud Shot"),
                MoveDatabase.Get("Body Slam"), MoveDatabase.Get("Rest"), MoveDatabase.Get("Ice Punch"),MoveDatabase.Get("Iron Defense")
            }
        ));

        Register(new  PokemonSpecies(
            "Geodude",
            PokemonType.Rock,
            PokemonType.Ground,
            40,
            80,
            100,
            30,
            30,
            20,
            new List<Ability>{AbilityDatabase.Get("Sturdy")},
            new List<Move> {
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Defense Curl"),MoveDatabase.Get("Rock Polish"),MoveDatabase.Get("Bulldoze"),
                MoveDatabase.Get("Rock Throw"),MoveDatabase.Get("Earthquake"),MoveDatabase.Get("Stone Edge"),MoveDatabase.Get("Mud Shot"),
                MoveDatabase.Get("Body Slam"),MoveDatabase.Get("Fire Punch"),MoveDatabase.Get("Thunder Punch"),MoveDatabase.Get("Rest"),
                MoveDatabase.Get("Flamethrower"),MoveDatabase.Get("Earth Power"),MoveDatabase.Get("Iron Defense"),MoveDatabase.Get("High Horsepower")
            }
        ));

        Register(new PokemonSpecies(
            "Yanma",
            PokemonType.Bug,
            PokemonType.Flying,
            65,
            65,
            45,
            75,
            45,
            95,
            new List<Ability> {AbilityDatabase.Get("Speed Boost")},
            new List<Move> {
                MoveDatabase.Get("Tackle"), MoveDatabase.Get("Quick Attack"), MoveDatabase.Get("U-Turn"),MoveDatabase.Get("Rest"),
                MoveDatabase.Get("Giga Drain"),MoveDatabase.Get("Swords Dance"),MoveDatabase.Get("Aerial Ace"),MoveDatabase.Get("Leech Life"),
                MoveDatabase.Get("Shadow Ball"),MoveDatabase.Get("Psychic"),MoveDatabase.Get("Air Cutter"),MoveDatabase.Get("Wing Attack"),
                MoveDatabase.Get("Air Slash"),MoveDatabase.Get("Bug Buzz"),MoveDatabase.Get("Ancient Power"),MoveDatabase.Get("Hypnosis")
            }
        ));
    }

    private static void Register(PokemonSpecies species) => _species[species.Name] = species;

    public static PokemonSpecies Get(string name) => _species[name];
}