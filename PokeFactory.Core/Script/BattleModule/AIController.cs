using System.Data;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;
using PokemonGame.FightModule;
using PokemonGame.MoveModule;
using PokemonGame.DataModule;
using PokemonGame.StatusModule;

namespace PokemonGame.BattleModule;

class AIController : IBattleController
{
    public string Name{get;}
    private static readonly Random random = new();
    private bool canStruggle=false;
    public Team Team{get;}
    public AIController(string name,Team team)
    {
        Name=name;
        Team= team;
    }

    public Task<BattleAction> ChooseAction(BattleField field)
    {
        var actions = GenerateActionsPossible(field).ToList();
        BattleAction action = actions.OrderByDescending(action => EvaluateAction(action, field)).First();

        if(canStruggle && action.Equals(new AttackAction(Team.Active, MoveDatabase.Get("Struggle"))))
        {
            Journal.Log($"{Team.Active.Nickname} has no PP left!");
            Journal.Log($"{Team.Active.Nickname} is forced to use Struggle!");
        }

        
        Team.Active.SelectMove = action.Move;
        return Task.FromResult(action);
    }

    public Task<Pokemon> ChooseSwitch(Team team, Pokemon current)
    {
        var pokemons = team.Pokemons.Where(p => p.Pv > 0 && p != current).ToList();
        return Task.FromResult(pokemons[random.Next(pokemons.Count)]);
    }

    private IEnumerable<BattleAction> GenerateActionsPossible(BattleField field)
    {
        Pokemon active = Team.Active;
        IEnumerable<Pokemon> ennemi = field.GetOpponent(active);

        if (!active.HasAnyMoveWithPP())
        {
            canStruggle=true;
            yield return new AttackAction(active, MoveDatabase.Get("Struggle"));
        }

        foreach (var move in active.Moves.Where(m => m.HasPP)) yield return new AttackAction(active, move);

        foreach (var p in Team.Pokemons.Where(p => p!= active && p.Pv > 0)) yield return new SwitchAction(active, Team, p);
    }
    private int EvaluateAction(BattleAction action, BattleField field)
    {
        return action switch
        {
            AttackAction atk => ScoreAttck(atk, field),
            SwitchAction sw => ScoreSwitch(sw,field),
            _=> 0
        };
    }

    private TurnOrderResult ActsBefore(Pokemon user, Pokemon ennemie, Move move)
    {
        if(move.Priority != 0) return move.Priority > 0 ? TurnOrderResult.AlwaysBefore : TurnOrderResult.AlwaysAfter;

        int userS = SpeedPokemon(user);
        int ennemieS = SpeedPokemon(ennemie);
        if(userS > ennemieS) return TurnOrderResult.AlwaysBefore;
        if(userS < ennemieS) return TurnOrderResult.AlwaysAfter;

        return TurnOrderResult.Uncertain;
    }

    private int ScoreAttck(AttackAction action, BattleField field)
    {
        Pokemon user = action.User;
        Pokemon ennemi = field.GetOpponent(action.User).First();
        bool moveOk=true;
        
        Move move = action.AttackMove;
        int scoreMove=0;

        user.HeldItem?.OnBeforeMove(user,move,ref moveOk);
        if (!moveOk)
        {
            return -int.MaxValue;//unpossible move
        }

        int dmgToOpponent = DamageCalculator.EstimateDamage(move,user,ennemi, field);
        int dmgTakeByEnnemie = DamageCalculator.EstimateBestDamage(ennemi, user, field);

        bool iKO = dmgToOpponent >= ennemi.Pv;
        bool heKOsMe = dmgTakeByEnnemie >= user.Pv;

        if(iKO && ActsBefore(user, ennemi, move) == TurnOrderResult.AlwaysBefore) scoreMove += 100000;
        if(iKO && ActsBefore(user, ennemi, move) == TurnOrderResult.Uncertain) scoreMove += 4000;

        if(iKO && !heKOsMe) scoreMove += 8000;

        if(heKOsMe && !iKO) scoreMove -= 3000;

        if(ForcesUserSwitch(move) &&  Team.HasAlivePokemonExcept(user)) scoreMove += 1000;

        if(ForcesUserSwitch(move) && heKOsMe && Team.HasAlivePokemonExcept(user) && ActsBefore(user, ennemi, move) == TurnOrderResult.AlwaysBefore) scoreMove += 6000;

        if(ForcesUserSwitch(move) && heKOsMe && Team.HasAlivePokemonExcept(user) && ActsBefore(user, ennemi, move) == TurnOrderResult.Uncertain) scoreMove += 1000;

        scoreMove += dmgToOpponent;
        if(move.NeverMiss) scoreMove +=200;

        scoreMove -= (int)(100 - move.Accuracy*StatBattleMultiplier.Get(user.BattleStats.GetStage(BattleStatsType.Accuracy))/StatBattleMultiplier.Get(ennemi.BattleStats.GetStage(BattleStatsType.Evasion))) *10;

        scoreMove -= (int) TypeChart.Disavantage(user, ennemi) * 500;

        if( ennemi.CurrentStatus == null ) scoreMove += CanApplyUsefulStatus(move,ennemi);

        if(LowerEnnemiStat(move,BattleStatsType.Speed)) scoreMove += 1000;
        if(RaisesStat(move,BattleStatsType.Speed)) scoreMove += 900;

        return scoreMove;
    }

    private int ScoreSwitch(SwitchAction action, BattleField field)
    {
        Pokemon newPoke = action.Target;
        Pokemon ennemi = field.GetOpponent(action.User).First();
        int score=-500;

        if(OpponentCanKo(action.User, ennemi, field))score += 1000;
        else score-= 1000;

        if(!OpponentCanKo(newPoke, ennemi, field)) score += 2000;

        score += (int) TypeChart.Advantage(newPoke, ennemi) * 1000;

        if(SpeedPokemon(newPoke) >= SpeedPokemon(ennemi) ) score+=500;
        
        return score;
    }

    private bool OpponentCanKo(Pokemon target, Pokemon ennemi, BattleField field) => DamageCalculator.EstimateBestDamage(ennemi, target, field) >= target.Pv;

    bool ForcesUserSwitch(Move move) => move.Effects.OfType<SelfSwitchEffect>().Any();

    bool RaisesStat(Move move, BattleStatsType Stat)
    {
        foreach (StatChangeEffect effect in move.Effects.OfType<StatChangeEffect>())
        {
            if(!effect.affectUser) continue;
            foreach( StatStageChange stat in effect.changes)
            {
                if(stat.StatType ==Stat && stat.Amount>0) return true;
            }
        }
        return false;
    }

    bool LowerEnnemiStat(Move move, BattleStatsType Stat)
    {
        foreach (StatChangeEffect effect in move.Effects.OfType<StatChangeEffect>())
        {
            if(effect.affectUser) continue;
            foreach( StatStageChange stat in effect.changes)
            {
                if(stat.StatType ==Stat && stat.Amount<0) return true;
            }
        }
        return false;
    }

    int CanApplyUsefulStatus(Move move, Pokemon target)
    {
        int score =0;
        foreach (StatusEffect effect in move.Effects.OfType<StatusEffect>())
        {
            StatusPrototype status = effect.StatusFactory();

            if(!status.CanReplace(target.CurrentStatus)) continue;
            if(status.StrategicValue >= 3)
            {
                score += status.StrategicValue * 200; // Strategis value is a little int between 1 and 8
                
            }
        }
        return score;
    }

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