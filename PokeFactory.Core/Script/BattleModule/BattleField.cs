using PokemonGame.CoreModule;
using PokemonGame.TerrainModule;
using PokemonGame.WeatherModule;
namespace PokemonGame.BattleModule;
class BattleField
{
    public Team team1{get;}
    public Team team2{get;}

    public IEnumerable<IBattleController> Controllers => new[] {Controller1, Controller2};
    public IEnumerable<Pokemon> ActivesPokemons => new[] {team1.Active,team2.Active};

    public IBattleController Controller1 {get;}
    public IBattleController Controller2 {get;}

    public ITerrainEffect? CurrentTerrain {get; set;}
    public int TerrainRemainingTurn {get; set;}

    public IWeatherEffect? CurrentWeather {get; set;}
    public int WeatherRemainingTurn {get; set;}

    private readonly Queue<Func<Task>> _postMoveActions = new();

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

    public void EnqueuePostMoveActions(Func<Task> action) => _postMoveActions.Enqueue(action);

    public async Task ResolvePostMoveActions()
    {
        while (_postMoveActions.Count > 0) await _postMoveActions.Dequeue().Invoke();
    }

    public void SetTerrain(ITerrainEffect terrain,int turns)
    {
        CurrentTerrain?.OnEnd(this);

        CurrentTerrain = terrain;
        TerrainRemainingTurn = turns;

        terrain.OnStart(this);
        BattleEvents.RaiseStateChanged();
    }
    public void EndTurnTerrain()
    {
        if(CurrentTerrain == null)return;
        TerrainRemainingTurn--;
        if (TerrainRemainingTurn <= 0)
        {
           EndTerrain();
        }

    }
    public void EndTerrain()
    {
        if(CurrentTerrain == null)return;
        CurrentTerrain.OnEnd(this);
        CurrentTerrain=null;
        BattleEvents.RaiseStateChanged();
    }

    public void SetWeather(IWeatherEffect weather, int turns)
    {
        CurrentWeather?.OnEnd(this);

        CurrentWeather = weather;
        WeatherRemainingTurn = turns;

        weather.OnStart(this);
        BattleEvents.RaiseStateChanged();
    }
    public void EndTurnWeather()
    {
        if(CurrentWeather == null)return;
        WeatherRemainingTurn--;
        if (WeatherRemainingTurn <= 0)
        {
           EndWeather();
        }
    }
    public void EndWeather()
    {
        if(CurrentWeather == null)return;
        CurrentWeather.OnEnd(this);
        CurrentWeather=null;
        BattleEvents.RaiseStateChanged();
    }
}