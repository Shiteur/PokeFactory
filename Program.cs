using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;

class Game
{
    static void Main()
    {
        
        // Create Abilities
        Ability overgrow = new Ability("Overgrow", "Powers up Grass-type moves when the Pokémon is in trouble.");
        Ability blaze = new Ability("Blaze", "Powers up Fire-type moves when the Pokémon is in trouble.");
        Ability torrent = new Ability("Torrent", "Powers up Water-type moves when the Pokémon is in trouble.");
       
        // Create Moves
        Move tackle = new Move("Tackle", PokemonType.Normal, MoveCategory.Physical, 40, 100, 35);
        Move vineWhip = new Move("Vine Whip", PokemonType.Grass, MoveCategory.Physical, 45, 100, 25);
        Move ember = new Move("Ember", PokemonType.Fire, MoveCategory.Special, 40, 100, 25);
        Move waterGun = new Move("Water Gun", PokemonType.Water, MoveCategory.Special, 40, 100, 25);
        Move bodySlam = new Move("Body Slam", PokemonType.Normal, MoveCategory.Physical, 85, 100, 15);

        // Create PokemonSpecies
        PokemonSpecies bulbasaurSpecies = new PokemonSpecies(
            "Bulbasaur",
            PokemonType.Grass,
            PokemonType.Poison,
            45, 
            49,
            49,
            65,
            65,
            45,
            new List<Ability> { overgrow },
            new List<Move> { tackle, vineWhip, bodySlam });

        PokemonSpecies charmanderSpecies = new PokemonSpecies(
            "Charmander",
            PokemonType.Fire,
            PokemonType.None,
            39,
            52,
            43,
            60,
            50,
            65,
            new List<Ability> { blaze },
            new List<Move> { tackle, ember, bodySlam });

        PokemonSpecies squirtleSpecies = new PokemonSpecies(
            "Squirtle",
            PokemonType.Water,
            PokemonType.None,
            44,
            48,
            65,
            50,
            64,
            43,
            new List<Ability> { torrent },
            new List<Move> { tackle, waterGun, bodySlam });

        // Create Pokemons
        Pokemon bulbasaur = new Pokemon(bulbasaurSpecies, 5);
        Pokemon charmander = new Pokemon(charmanderSpecies, 5);
        Pokemon squirtle = new Pokemon(squirtleSpecies, 5);

        // Teach Move to Pokemons
        bulbasaur.LearnMove(tackle);
        bulbasaur.LearnMove(vineWhip);
        bulbasaur.LearnMove(bodySlam);
        squirtle.LearnMove(tackle);
        squirtle.LearnMove(waterGun);
        squirtle.LearnMove(bodySlam);

        // Start a Battle
        SingleBattle battle = new SingleBattle(bulbasaur, squirtle);
        battle.Start();

    }
}