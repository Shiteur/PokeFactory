using PokemonGame.CoreModule;

namespace PokemonGame.BattleModule;
class SwitchAction : BattleAction
{
    private readonly Team _team;
    private readonly Pokemon _target;
    public Pokemon Target => _target;

    public SwitchAction(Pokemon user, Team team, Pokemon target) : base(user, priority: 6,null)// 6 to be over the max priority move
    {
        _team = team;
        _target = target;
    }

    public override void Execute(BattleField field)
    {
        if(_team.Active != User) return;

        _team.Switch(_target,field.GetOpponent(User).First(), field);
        Console.WriteLine($"{User.Nickname} was withdrown!");
        Console.WriteLine($"{_target.Nickname} entered the battle!");
    }
}