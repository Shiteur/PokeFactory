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
            875,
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
                MoveDatabase.Get("Rest"),MoveDatabase.Get("Charm"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Charmander",
            875,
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
                MoveDatabase.Get("Breaking Swipe"),MoveDatabase.Get("Fire Fang"),MoveDatabase.Get("Fire Punch"),MoveDatabase.Get("Thunder Punch"),
                MoveDatabase.Get("Crunch"),MoveDatabase.Get("Dragon Breath"),MoveDatabase.Get("Dargon Tail"),MoveDatabase.Get("Body Slam"),
                MoveDatabase.Get("Rest"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Squirtle",
            875,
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
                MoveDatabase.Get("Body Slam"), MoveDatabase.Get("Rest"), MoveDatabase.Get("Ice Punch"),MoveDatabase.Get("Iron Defense"),
                MoveDatabase.Get("Headbutt"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Pidgey",
            500,
            PokemonType.Normal,
            PokemonType.Flying,
            40,
            45,
            40,
            35,
            35,
            56,
            new List<Ability>{AbilityDatabase.Get("Keen Eye")},
            new List<Move>{
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Growl"),MoveDatabase.Get("Gust"),MoveDatabase.Get("Quick Attack"),
                MoveDatabase.Get("Twister"),MoveDatabase.Get("Wing Attack"),MoveDatabase.Get("Air Slash"),MoveDatabase.Get("Hurricane"),
                MoveDatabase.Get("Brave Bird"),MoveDatabase.Get("Aerial Ace"),MoveDatabase.Get("U-Turn"),MoveDatabase.Get("Headbutt"),
                MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Pikachu",
            500,
            PokemonType.Electric,
            PokemonType.None,
            35,
            55,
            40,
            50,
            50,
            90,
            new List<Ability>{AbilityDatabase.Get("Static")},
            new List<Move>{
                MoveDatabase.Get("Tail Whip"),MoveDatabase.Get("Growl"),MoveDatabase.Get("Quick Attack"),MoveDatabase.Get("Thunder Wave"),
                MoveDatabase.Get("Disarming Voice"),MoveDatabase.Get("Draining Kiss"),MoveDatabase.Get("Volt Switch"),MoveDatabase.Get("Body Slam"),
                MoveDatabase.Get("Rest"),MoveDatabase.Get("Thunder Punch"),MoveDatabase.Get("Surf"),MoveDatabase.Get("Nuzzle"),
                MoveDatabase.Get("Thunder Shock"),MoveDatabase.Get("Charge Beam"),MoveDatabase.Get("Thunderbolt"),MoveDatabase.Get("Thunder"),
                MoveDatabase.Get("Play Rough"),MoveDatabase.Get("Charm"),MoveDatabase.Get("Nasty Plot"),MoveDatabase.Get("Swift"),
                MoveDatabase.Get("Protect")
            }
        ));

        Register(new  PokemonSpecies(
            "Geodude",
            500,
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
                MoveDatabase.Get("Flamethrower"),MoveDatabase.Get("Earth Power"),MoveDatabase.Get("Iron Defense"),MoveDatabase.Get("High Horsepower"),
                MoveDatabase.Get("Stealth Rock"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Gastly",
            500,
            PokemonType.Ghost,
            PokemonType.Poison,
            30,
            35,
            30,
            100,
            35,
            80,
            new List<Ability>{AbilityDatabase.Get("Levitate")},
            new List<Move>{
                MoveDatabase.Get("Hypnosis"),MoveDatabase.Get("Shadow Ball"),MoveDatabase.Get("Rest"),MoveDatabase.Get("Dark Pulse"),
                MoveDatabase.Get("Psychic"),MoveDatabase.Get("Acid Spray"),MoveDatabase.Get("Fire Punch"),MoveDatabase.Get("Thunder Punch"),
                MoveDatabase.Get("Ice Punch"),MoveDatabase.Get("Will-O-Wisp"),MoveDatabase.Get("Giga Drain"),MoveDatabase.Get("Energy Ball"),
                MoveDatabase.Get("Thunderbolt"),MoveDatabase.Get("Nasty Plot"),MoveDatabase.Get("Sludge Bomb"),MoveDatabase.Get("Thunder"),
                MoveDatabase.Get("Toxic"),MoveDatabase.Get("Sludge Wave"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Dratini",
            500,
            PokemonType.Dragon,
            PokemonType.None,
            41,
            64,
            45,
            50,
            50,
            50,
            new List<Ability>{AbilityDatabase.Get("Shed Skin")},
            new List<Move>{
                MoveDatabase.Get("Thunder Wave"),MoveDatabase.Get("Dargon Tail"),MoveDatabase.Get("Aqua Tail"),MoveDatabase.Get("Dragon Dance"),
                MoveDatabase.Get("Hyper Beam"),MoveDatabase.Get("Body Slam"),MoveDatabase.Get("Rest"),MoveDatabase.Get("Surf"),
                MoveDatabase.Get("Flamethrower"),MoveDatabase.Get("Thunderbolt"),MoveDatabase.Get("Ice Beam"),MoveDatabase.Get("Hydro Pump"),
                MoveDatabase.Get("Blizzard"),MoveDatabase.Get("Giga Impact"),MoveDatabase.Get("Dragon Pulse"),MoveDatabase.Get("Thunder"),
                MoveDatabase.Get("Breaking Swipe"),MoveDatabase.Get("Dragon Rush"),MoveDatabase.Get("Twister"),MoveDatabase.Get("Waterfall"),
                MoveDatabase.Get("Iron Head"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Yanma",
            500,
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
                MoveDatabase.Get("Air Slash"),MoveDatabase.Get("Bug Buzz"),MoveDatabase.Get("Ancient Power"),MoveDatabase.Get("Hypnosis"),
                MoveDatabase.Get("Protect"),MoveDatabase.Get("Detect")
            }
        ));

        Register(new PokemonSpecies(
            "Ralts",
            500,
            PokemonType.Psychic,
            PokemonType.Fairy,
            28,
            25,
            25,
            45,
            35,
            40,
            new List<Ability>{AbilityDatabase.Get("Synchronise")},
            new List<Move>{
                MoveDatabase.Get("Growl"),MoveDatabase.Get("Disarming Voice"),MoveDatabase.Get("Confusion"),MoveDatabase.Get("Hypnosis"),
                MoveDatabase.Get("Draining Kiss"),MoveDatabase.Get("Psybeam"),MoveDatabase.Get("Charm"),MoveDatabase.Get("Calm Mind"),
                MoveDatabase.Get("Psychic"),MoveDatabase.Get("Magical Leaf"),MoveDatabase.Get("Swift"),MoveDatabase.Get("Body Slam"),
                MoveDatabase.Get("Fire Punch"),MoveDatabase.Get("Thunder Punch"),MoveDatabase.Get("Ice Punch"),MoveDatabase.Get("Dazzling Gleam"),
                MoveDatabase.Get("Thunder Wave"),MoveDatabase.Get("Rest"),MoveDatabase.Get("Will-O-Wisp"),MoveDatabase.Get("Shadow Ball"),
                MoveDatabase.Get("Thunderbolt"),MoveDatabase.Get("Protect")
            }
        ));

        Register(new PokemonSpecies(
            "Starly",
            500,
            PokemonType.Normal,
            PokemonType.Flying,
            40,
            55,
            30,
            30,
            30,
            60,
            new List<Ability>{AbilityDatabase.Get("Keen Eye")},
            new List<Move>{
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Growl"),MoveDatabase.Get("Quick Attack"),MoveDatabase.Get("Wing Attack"),
                MoveDatabase.Get("Aerial Ace"),MoveDatabase.Get("Brave Bird"),MoveDatabase.Get("Protect"),MoveDatabase.Get("Acrobatics"),
                MoveDatabase.Get("Thief"),MoveDatabase.Get("U-Turn"),MoveDatabase.Get("Air Cutter"),MoveDatabase.Get("Air Slash"),
                MoveDatabase.Get("Hurricane"),MoveDatabase.Get("Swift"),MoveDatabase.Get("Rest")
            }
        ));

        Register(new PokemonSpecies(
            "Hippopotas",
            500,
            PokemonType.Ground,
            PokemonType.None,
            68,
            72,
            78,
            38,
            42,
            32,
            new List<Ability> { AbilityDatabase.Get("Sand Stream") },
            new List<Move> {
                MoveDatabase.Get("Tackle"),MoveDatabase.Get("Body Slam"),MoveDatabase.Get("Roar"),MoveDatabase.Get("Fire Fang"),
                MoveDatabase.Get("Sunny Day"),MoveDatabase.Get("Thunder Fang"),MoveDatabase.Get("Sandstorm"),MoveDatabase.Get("Stealth Rock"),
                MoveDatabase.Get("Stone Edge"),MoveDatabase.Get("Earthquake"),MoveDatabase.Get("Bulldoze"),MoveDatabase.Get("Mud Shot"),
                MoveDatabase.Get("Earth Power"),MoveDatabase.Get("High Horsepower"),MoveDatabase.Get("Rest"),MoveDatabase.Get("Ice Fang"),
                MoveDatabase.Get("Bite"),MoveDatabase.Get("Crunch")
            }
        ));

        Register(new PokemonSpecies(
            "Grookey",
            875,
            PokemonType.Grass,
            PokemonType.None,
            50,
            65,
            50,
            40,
            40,
            65,
            new List<Ability> { AbilityDatabase.Get("Overgrow"), AbilityDatabase.Get("Grassy Surge") },
            new List<Move>{
                MoveDatabase.Get("Scratch"),MoveDatabase.Get("Growl"),MoveDatabase.Get("Swift"),MoveDatabase.Get("Body Slam"),
                MoveDatabase.Get("Swords Dance"),MoveDatabase.Get("Razor Leaf"),MoveDatabase.Get("Branch Poke"),MoveDatabase.Get("Wood Hammer"),
                MoveDatabase.Get("Giga Drain"),MoveDatabase.Get("Energy Ball"),MoveDatabase.Get("Seed Bomb"),MoveDatabase.Get("Magical Leaf"),
                MoveDatabase.Get("Grassy Terrain"),MoveDatabase.Get("Leech Seed"),MoveDatabase.Get("Fake Out"),MoveDatabase.Get("Acrobatics"),
                MoveDatabase.Get("U-Turn"),MoveDatabase.Get("Rest"),MoveDatabase.Get("Sunny Day"),MoveDatabase.Get("Thief"),MoveDatabase.Get("Knock Off")

            }
        ));
    }

    private static void Register(PokemonSpecies species) => _species[species.Name] = species;

    public static PokemonSpecies Get(string name) => _species[name];
}