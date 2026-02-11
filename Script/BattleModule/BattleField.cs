using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
class BattleField
{
    public Team team1{get;}
    public Team team2{get;}

    public IEnumerable<IBattleController> Controllers => new[] {Controller1, Controller2};
    public IEnumerable<Pokemon> ActivesPokemons => new[] {team1.Active,team2.Active};

    public IBattleController Controller1 {get;}
    public IBattleController Controller2 {get;}

    private readonly Queue<Action> _postMoveActions = new();

    public BattleField(IBattleController controller1, IBattleController controller2)
    {
        Controller1=controller1;
        Controller2=controller2;

        this.team1=controller1.Team;
        this.team2=controller2.Team;
    }

    public IEnumerable<Pokemon> GetOpponent(Pokemon pokemon)
    {
        bool found = false;
        if(pokemon == team1.Active)
        {
            yield return team2.Active;
            found = true;
        }
        if(pokemon == team2.Active)
        {
            yield return team1.Active;
            found = true;
        }
        if(!found) throw new ArgumentException("Pokemon is not active on the battlefield");
    }

    public IEnumerable<Pokemon> GetAllies(Pokemon pokemon)
    {
        yield return pokemon;
    }

    public Team GetTeamOf(Pokemon pokemon) => team1.Active == pokemon ? team1 : team2;

    public SideConditon GetSideOf(Pokemon pokemon) => team1.Active == pokemon ? team1.TeamSideCondition : team2.TeamSideCondition;
    public SideConditon GetOpposingSide(Pokemon pokemon) => team1.Active == pokemon ? team2.TeamSideCondition : team1.TeamSideCondition;

    public IBattleController GetController(Team team) => team == team1 ? Controller1 : Controller2;

    public void EnqueuePostMoveActions(Action action) => _postMoveActions.Enqueue(action);

    public void ResolvePostMoveActions()
    {
        while (_postMoveActions.Count > 0) _postMoveActions.Dequeue().Invoke();
    }
}