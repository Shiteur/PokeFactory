using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using PokemonGame.AbilityModule;
using PokemonGame.MoveModule;

class Game
{
    static void Main()
    {
        
        // Create Abilities
        Ability overgrow = new Overgrow();
        Ability blaze = new Blaze();
        Ability torrent = new Torrent();
       
        // Create Moves
        Move tackle = MoveDatabase.Get("Tackle");
        Move vineWhip = MoveDatabase.Get("Vine Whip");
        Move ember = MoveDatabase.Get("Ember");
        Move waterGun = MoveDatabase.Get("Water Gun");
        Move bodySlam = MoveDatabase.Get("Body Slam");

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