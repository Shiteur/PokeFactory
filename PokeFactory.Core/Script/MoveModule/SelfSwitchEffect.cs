using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;

class SelfSwitchEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        var team = field.GetTeamOf(user);

        if(!team.HasAlivePokemonExcept(user)) return;  

        field.EnqueuePostMoveActions(async () =>
        {
            IBattleController controller = field.GetController(team);
            Journal.Log($"{user.Nickname} went back to its Trainer!");
            Pokemon next = await controller.ChooseSwitch(team,user);
            Journal.Log($"{next.Nickname} entered the battle !");
            team.Switch(next,field.GetOpponent(user).First(), field);
        });
    }
}