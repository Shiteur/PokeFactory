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
        Ability speedBoost = new SpeedBoost();
       
        // Create Moves
        Move tackle = MoveDatabase.Get("Tackle");
        Move vineWhip = MoveDatabase.Get("Vine Whip");
        Move ember = MoveDatabase.Get("Ember");
        Move waterGun = MoveDatabase.Get("Water Gun");
        Move bodySlam = MoveDatabase.Get("Body Slam");
        Move quickAttack= MoveDatabase.Get("Quick Attack");
        Move uTurn = MoveDatabase.Get("U-Turn");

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
            new List<Move> { tackle, vineWhip, bodySlam }
        );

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
            new List<Move> { tackle, ember, bodySlam }
        );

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
            new List<Move> { tackle, waterGun, bodySlam }
        );

        PokemonSpecies yanmaSpecies = new PokemonSpecies(
            "Yanma",
            PokemonType.Bug,
            PokemonType.Flying,
            65,
            65,
            45,
            75,
            45,
            95,
            new List<Ability> {speedBoost},
            new List<Move> {tackle, quickAttack, uTurn}
        );

        // Create Pokemons
        Pokemon bulbasaur = new Pokemon(bulbasaurSpecies, 5);
        Pokemon charmander = new Pokemon(charmanderSpecies, 5);
        Pokemon squirtle = new Pokemon(squirtleSpecies, 5);
        Pokemon yanma = new Pokemon(yanmaSpecies, 5);

        // Teach Move to Pokemons
        bulbasaur.LearnMove(tackle);
        bulbasaur.LearnMove(vineWhip);
        bulbasaur.LearnMove(bodySlam);
        squirtle.LearnMove(tackle);
        squirtle.LearnMove(waterGun);
        squirtle.LearnMove(bodySlam);
        charmander.LearnMove(tackle);
        charmander.LearnMove(ember);
        charmander.LearnMove(bodySlam);
        yanma.LearnMove(tackle);
        yanma.LearnMove(quickAttack);
        yanma.LearnMove(uTurn);

        //Create two team of two pokemon:
        Team player = new Team(new[]{bulbasaur,charmander},true);
        Team IA = new Team(new[]{squirtle,yanma},true);

        //Controller
        PlayerController cPlayer = new PlayerController("PlayerTest1",player);
        AIController cAI = new AIController("AITest1",IA);

        //BattleField
        BattleField stadium = new BattleField(cPlayer,cAI);

        //Battle
        Battle battle = new Battle(stadium);
        battle.StartBattle();

    }
}