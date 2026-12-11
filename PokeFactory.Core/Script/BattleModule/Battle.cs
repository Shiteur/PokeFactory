using PokemonGame.CoreModule;
using PokemonGame.StatsModule;
using PokemonGame.TerrainModule;

namespace PokemonGame.BattleModule;
class Battle
{
    public BattleField field;
    public IBattleController ControllerPlayer1;
    public IBattleController ControllerPlayer2;

    public Battle(BattleField field)
    {
        this.field = field;
        ControllerPlayer1 = field.Controller1;
        ControllerPlayer2 = field.Controller2;
    }

    public async Task StartBattle()
    {
        Journal.Log($"{ControllerPlayer1.Name} vs {ControllerPlayer2.Name} !");
        Journal.Log($"{ControllerPlayer1.Name} choose to start with {field.team1.Active.Nickname}!");
        Journal.Log($"{ControllerPlayer2.Name} choose to start with {field.team2.Active.Nickname}!");
        field.team1.Active.OnSwitchIn(field.team2.Active,field);
        field.team2.Active.OnSwitchIn(field.team1.Active,field);

        await BattleExecution();
    }

    public async Task BattleExecution()
    {
        while (!IsBattleOver(field))
        {
            await TurnAction();
        }
        if (!field.team1.HasAlivePokemon()) Journal.Log($"{ControllerPlayer2.Name} wins!");
        else Journal.Log($"{ControllerPlayer1.Name} wins!");
    }

    public async Task TurnAction()
    {
        //SelectActions
        BattleAction player1Action = await ControllerPlayer1.ChooseAction(field);
        BattleAction player2Action = await ControllerPlayer2.ChooseAction(field);

        //OrderActions
        List<BattleAction> OrderedActions = new[] {player1Action, player2Action}
        .OrderByDescending( action => action.Priority)
        .ThenByDescending(action => SpeedPokemon(action.User))
        .ThenBy(_ => Random.Shared.Next())
        .ToList();

        //TurnStart Action
        foreach (Pokemon pokemon in field.ActivesPokemons.OrderByDescending(p => SpeedPokemon(p)))
        {
            if(pokemon.Pv > 0)      //Security
            pokemon.OnTurnStart();
        }

        //Execute Action
        foreach (BattleAction action in OrderedActions)
        {
            if(action.User.Pv > 0 && action.User.CanAct())  //Dead Pokemon don't attack
            {
                action.Execute(field);
            }


            await field.ResolvePostMoveActions(); //Resolve Post Action
        }

        //TurnEnd Action
        foreach (Pokemon pokemon in field.ActivesPokemons.OrderByDescending(p => SpeedPokemon(p)))
        {
            if (pokemon.Pv > 0)  //Security
            {     
                pokemon.OnTurnEnd(field);
                if (pokemon.Pv <= 0) continue; //Security
                if (field.CurrentTerrain is GrassyTerrain && !pokemon.IsFlying())
                {
                    pokemon.Heal(pokemon.MaxPv / 16);
                }
                if (field.CurrentWeather != null) field.CurrentWeather.OnEndTurn(pokemon, field);
            }
        }
        field.EndTurnTerrain();
        field.EndTurnWeather();
        await HandleDeaths(field);
    }

    public async Task HandleDeaths(BattleField field)
    {
        foreach(IBattleController controller in field.Controllers)
        {
            Team team = controller.Team;
            if(team.Active.Pv <= 0)
            {
                Journal.Log($"{team.Active.Nickname} fainted!");

                if(!team.HasAlivePokemon()) continue;

                Pokemon newActive = await controller.ChooseSwitch(team, team.Active);
                team.Switch(newActive,field.GetOpponent(team.Active).First(), field);

                Journal.Log($"{newActive.Nickname} entered the battle !");
            }
        }
    }

    private bool IsBattleOver(BattleField field) => !field.team1.HasAlivePokemon() || !field.team2.HasAlivePokemon();

    public int SpeedPokemon(Pokemon pokemon)
    {
        double para1=1.0;
        if(pokemon.CurrentStatus != null && pokemon.CurrentStatus.ReducesSpeed)
        {
            para1=0.5;
        }
        if(pokemon.HeldItem!=null)
        return (int)Math.Floor(pokemon.HeldItem.ModifyStat(BattleStatsType.Speed, pokemon.Speed * StatBattleMultiplier.Get(pokemon.BattleStats.GetStage(BattleStatsType.Speed))*para1));
        
        return (int)Math.Floor(pokemon.Speed * StatBattleMultiplier.Get(pokemon.BattleStats.GetStage(BattleStatsType.Speed))*para1);
    }
}