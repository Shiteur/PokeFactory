using PokemonGame;
using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.DataModule;

class Game
{
    static async Task Main()
    {
        Journal.Message += Console.WriteLine;
        //Create Pokemon for test
        PokemonSet poke1 = PokemonSetDatabase.Get("Bulbasure Set Training");
        PokemonSet poke2 = PokemonSetDatabase.Get("Charmander Set Training");
        PokemonSet poke3 = PokemonSetDatabase.Get("Squirtle Set Training");

        PokemonSet poke4 = PokemonSetDatabase.Get("Pidgey Set Training");
        PokemonSet poke5 = PokemonSetDatabase.Get("Geodude Set Training");
        PokemonSet poke6 = PokemonSetDatabase.Get("Yanma Set Training");

        PokemonSet poke7 = PokemonSetDatabase.Get("Hippopotas Set Training");
        PokemonSet poke8 = PokemonSetDatabase.Get("Grookey Set Training");

        //Create two team of two pokemon:
        Team player = new Team(new[] { PokemonFactory.CreateFromSet(poke8), PokemonFactory.CreateFromSet(poke3), PokemonFactory.CreateFromSet(poke5), PokemonFactory.CreateFromSet(poke7) }, true);
        Team IA = new Team(new[] { PokemonFactory.CreateFromSet(poke1), PokemonFactory.CreateFromSet(poke2), PokemonFactory.CreateFromSet(poke4), PokemonFactory.CreateFromSet(poke6) }, true);

        //Controller
        PlayerController cPlayer = new PlayerController("PlayerTest1",player);
        AIController cAI = new AIController("AITest1",IA);

        //BattleField
        BattleField stadium = new BattleField(cPlayer,cAI);

        //Battle
        Battle battle = new Battle(stadium);
        await battle.StartBattle();
    }
}