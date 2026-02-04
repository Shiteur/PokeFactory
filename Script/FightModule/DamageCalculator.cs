using PokemonGame.DataModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;
using PokemonGame.MoveModule;
using System.Diagnostics.CodeAnalysis;

namespace PokemonGame.FightModule;
static class DamageCalculator
{
    private static readonly Random random = new Random();
    public static int EstimateDamage(Move move,Pokemon attacker, Pokemon target)
    {

        int attackStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(attacker.Attack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack))) : (int)Math.Floor(attacker.SpeAttack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack)));
        int defenseStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(target.Defense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense))) : (int)Math.Floor(target.SpeDefense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.SpeDefense)));
        int power = (int)(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target)); 

        //Simplifed damage formula
        double Stab = 1.0;
        double TypeEffectiveness1=1.0;
        double TypeEffectiveness2=1.0;
        foreach(var moveType in move.Type){
            TypeEffectiveness1 = TypeChart.GetEffectivness(moveType, target.Species.Type1);
            TypeEffectiveness2 = TypeChart.GetEffectivness(moveType, target.Species.Type2);
            if(attacker.Species.Type1 == moveType || attacker.Species.Type2 == moveType){
                Stab = 1.5;
                continue;
            }
        }
        double burn=1.0;
        if(attacker.CurrentStatus != null && attacker.CurrentStatus.ReducesPhysicalDamage)
        {
            burn=0.5;
        }
        double MOD2 = attacker.HeldItem !=null? attacker.HeldItem.mod2 : 1.0;
        
        double damage = (((( ( ( (attacker.Level * 2 /5)+2 ) * power * attackStat / 50) /defenseStat )* burn) +2) *MOD2/100)* Stab * TypeEffectiveness1 * TypeEffectiveness2;
        
        int damageInt = (int)Math.Floor(damage);
        target.CurrentAbility.OnBeforeDamage(target,attacker,move, ref damageInt);
        if(target.HeldItem != null) target.HeldItem.OnBeforeDamage(target, ref damageInt);
        
        return Math.Max(1, damageInt);
    }

    public static int CalculateDamage(Move move,Pokemon attacker, Pokemon target){
        int attackStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(attacker.Attack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack))) : (int)Math.Floor(attacker.SpeAttack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack)));
        int defenseStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(target.Defense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense))) : (int)Math.Floor(target.SpeDefense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.SpeDefense)));
        int power = (int)(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target)); 

        int miss = random.Next(1, 101);
        int accuracy = move.Accuracy* (int)Math.Floor( StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Accuracy))  / StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Evasion))  );
        if(miss > accuracy && !move.NeverMiss){
            Console.WriteLine($"{attacker.Nickname}'s {move.Name} missed!");
            return 0;
        }

        //Simplifed damage formula
        double Stab = 1.0;
        double TypeEffectiveness1=1.0;
        double TypeEffectiveness2=1.0;
        foreach(var moveType in move.Type){
            TypeEffectiveness1 = TypeChart.GetEffectivness(moveType, target.Species.Type1);
            TypeEffectiveness2 = TypeChart.GetEffectivness(moveType, target.Species.Type2);
            if(attacker.Species.Type1 == moveType || attacker.Species.Type2 == moveType){
                Stab = 1.5;
                continue;
            }
        }

        double burn=1.0;
        if(attacker.CurrentStatus != null && attacker.CurrentStatus.ReducesPhysicalDamage)
        {
            burn=0.5;
        }

        bool isCritical = CriticalHit.IsCritical();
        double criticalMultiplier = isCritical ? 1.5 : 1.0;
        if(isCritical){
            Console.WriteLine("A critical hit!");
        }
        double MOD2 = attacker.HeldItem !=null? attacker.HeldItem.mod2 : 1.0;
        double damage = (((( ( ( (attacker.Level * 2 /5)+2 ) * power * attackStat / 50) /defenseStat)* burn) +2)* criticalMultiplier *MOD2* random.Next(85, 101)/100)* Stab * TypeEffectiveness1 * TypeEffectiveness2;
        int damageInt = (int)Math.Floor(damage);
        target.CurrentAbility.OnBeforeDamage(target,attacker,move, ref damageInt);
        if(target.HeldItem != null) target.HeldItem.OnBeforeDamage(target, ref damageInt);
        
        return Math.Max(1, damageInt);
    }

    public static int EstimateBestDamage(Pokemon attacker, Pokemon target)
    {
        int bestDamage=0;

        foreach(var move in attacker.Moves){
            if(!move.HasPP || move.Category == MoveCategory.Status) continue;

            int damage = EstimateDamage(move, attacker, target);
            if(damage > bestDamage){
                bestDamage = damage;
            }
        }
    
        return bestDamage;
    }
}