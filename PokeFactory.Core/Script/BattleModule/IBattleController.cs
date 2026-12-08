using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
interface IBattleController
{
    string Name{get;}
    Team Team{get;}
    Task<BattleAction> ChooseAction(BattleField field);
    Task<Pokemon> ChooseSwitch(Team team, Pokemon current);
}