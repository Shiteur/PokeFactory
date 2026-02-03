using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
interface IBattleController
{
    BattleAction ChooseAction(BattleField field);
    Pokemon ChooseSwitch(Team team, Pokemon current);
}