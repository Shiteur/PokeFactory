using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
class BattleField
{
    public Team team1{get;}
    public Team team2{get;}

    public IBattleController Controller1 {get;}
    public IBattleController Controller2 {get;}

    private readonly Queue<Action> _postMoveActions = new();

    public BattleField(Team team1, IBattleController controller1, Team team2, IBattleController controller2)
    {
        this.team1=team1;
        this.team2=team2;

        Controller1=controller1;
        Controller2=controller2;
    }

    public IEnumerable<Pokemon> GetOpponent(Pokemon pokemon)
    {
        if(pokemon == team1.Active) yield return team2.Active;
        if(pokemon == team2.Active) yield return team1.Active;

        throw new ArgumentException("Pokemon is not active on the battlefield");
    }

    public IEnumerable<Pokemon> GetAllies(Pokemon pokemon)
    {
        yield return pokemon;
    }

    public Team GetTeamOf(Pokemon pokemon) => team1.Active == pokemon ? team1 : team2;

    public IBattleController GetController(Team team) => team == team1 ? Controller1 : Controller2;

    public void EnqueuePostMoveActions(Action action) => _postMoveActions.Enqueue(action);

    public void ResolvePostMoveActions()
    {
        while (_postMoveActions.Count > 0) _postMoveActions.Dequeue().Invoke();
    }
}