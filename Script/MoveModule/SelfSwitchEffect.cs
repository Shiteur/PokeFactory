using PokemonGame.BattleModule;
using PokemonGame.CoreModule;

namespace PokemonGame.MoveModule;

class SelfSwitchEffect : IMoveEffect
{
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        var team = field.GetTeamOf(user);

        if(!team.HasAlivePokemonExcept(user)) return;  

        field.EnqueuePostMoveActions(() =>
        {
            IBattleController controller = field.GetController(team);
            Console.WriteLine($"{user.Nickname} went back to its Trainer!");
            Pokemon next = controller.ChooseSwitch(team,user);
            Console.WriteLine($"{next.Nickname} entered the battle !");
            team.Switch(next,field.GetOpponent(user).First(), field);
        });
    }
}