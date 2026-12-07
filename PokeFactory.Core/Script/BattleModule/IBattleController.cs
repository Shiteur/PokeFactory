using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
interface IBattleController
{
    string Name{get;}
    Team Team{get;}
    BattleAction ChooseAction(BattleField field);
    Pokemon ChooseSwitch(Team team, Pokemon current);
}