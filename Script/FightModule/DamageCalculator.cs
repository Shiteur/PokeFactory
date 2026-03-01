using PokemonGame.DataModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;
using PokemonGame.MoveModule;
using PokemonGame.BattleModule;

namespace PokemonGame.FightModule;
static class DamageCalculator
{
    private static readonly Random random = new Random();
    public static int EstimateDamage(Move move,Pokemon attacker, Pokemon target, BattleField field)
    {

        int attackStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(attacker.Attack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack))) : (int)Math.Floor(attacker.SpeAttack * StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack)));
        int defenseStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(target.Defense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense))) : (int)Math.Floor(target.SpeDefense * StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.SpeDefense)));
        int power;
        if(field.CurrentTerrain != null)
        power = (int) Math.Floor(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target) * field.CurrentTerrain.ModifyDamage(move, attacker, target));
        else
        power = (int) Math.Floor(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target));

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

        int damage = attacker.Level *2 / 5 + 2;
        damage = damage * power * attackStat;
        damage /= defenseStat;
        damage /= 50;
        damage += 2;

        if(field.CurrentWeather != null) field.CurrentWeather.ModifyMoveDamage(move,attacker,target,ref damage);

        if(Stab > 1.0) damage = ApplyModifier(damage, Stab);

        damage = ApplyModifier(damage, TypeEffectiveness1 * TypeEffectiveness2);

        if(burn < 1.0) damage = ApplyModifier(damage, burn);
        if(attacker.HeldItem != null) damage = ApplyModifier(damage, MOD2);// actually only LifeOrb modify here
        
        return Math.Max(1, damage);
    }
    public static bool Miss(Move move, Pokemon attacker, Pokemon target, BattleField field)
    {
        int miss = random.Next(1, 101);
        int accuracyMove=move.Accuracy;
        bool neverMiss = move.NeverMiss;
        if(field.CurrentWeather != null)field.CurrentWeather.ModifyAccuracy(move,attacker,target,ref accuracyMove,ref neverMiss);
        int accuracy = accuracyMove* (int)Math.Floor( StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Accuracy))  / StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Evasion))  );
        if(miss > accuracy && !neverMiss){
            Console.WriteLine($"{attacker.Nickname}'s {move.Name} missed {target.Nickname}!");
            return true;
        }
        return false;
    }

    public static int CalculateDamage(Move move,Pokemon attacker, Pokemon target, BattleField field){
        //Loock if the attack is a critique
        bool isCritical = CriticalHit.IsCritical();
        double criticalMultiplier = isCritical ? 1.5 : 1.0;

        // If critical hit we negate the malus for attaque and plus for deffense
        double attackBoost;
        double defenseBoost;
        int attackStat;
        int defenseStat;
        int useless=0;
        if(isCritical){
            Console.WriteLine("A critical hit!");
            if (move.Category == MoveCategory.Physical)
            {
                attackBoost = StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack)) < 1 ? 1 : StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack));
                defenseBoost = StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense)) > 1 ? 1 : StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense));
                attackStat = attacker.Attack;
                defenseStat = target.Defense;
                if(field.CurrentWeather != null)field.CurrentWeather.ModifyStats(target,ref defenseStat,ref useless);
            }
            else
            {
                attackBoost = StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack)) < 1 ? 1 : StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack));
                defenseBoost = StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.SpeDefense)) > 1 ? 1 : StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense));
                attackStat = attacker.SpeAttack;
                defenseStat = target.SpeDefense;
                if(field.CurrentWeather != null)field.CurrentWeather.ModifyStats(target,ref useless,ref defenseStat);
            }
        }
        else
        {
            if (move.Category == MoveCategory.Physical)
            {
                attackBoost = StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.Attack));
                defenseBoost = StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.Defense));
                attackStat = attacker.Attack;
                defenseStat = target.Defense;
                if(field.CurrentWeather != null)field.CurrentWeather.ModifyStats(target,ref defenseStat,ref useless);
            }
            else
            {
                attackBoost = StatBattleMultiplier.Get(attacker.BattleStats.GetStage(BattleStatsType.SpeAttack));
                defenseBoost = StatBattleMultiplier.Get(target.BattleStats.GetStage(BattleStatsType.SpeDefense));
                attackStat = attacker.SpeAttack;
                defenseStat = target.SpeDefense;
                if(field.CurrentWeather != null)field.CurrentWeather.ModifyStats(target,ref useless,ref defenseStat);
            }
        }
        if(attacker.HeldItem != null)
        {
            attackStat = move.Category == MoveCategory.Physical? (int)Math.Floor(attacker.HeldItem.ModifyStat(BattleStatsType.Attack, attackStat * attackBoost)) : (int)Math.Floor(attacker.HeldItem.ModifyStat(BattleStatsType.SpeAttack, attackStat * attackBoost));
        }
        else
        {
            attackStat = (int)Math.Floor(attackStat * attackBoost);
        }
        if(target.HeldItem != null)
        {
            defenseStat = move.Category == MoveCategory.Physical? (int)Math.Floor(target.HeldItem.ModifyStat(BattleStatsType.Defense, defenseStat * defenseBoost)) : (int)Math.Floor(target.HeldItem.ModifyStat(BattleStatsType.SpeDefense, defenseStat * defenseBoost));
        }
        else
        {
            defenseStat = (int)Math.Floor(defenseStat * defenseBoost);
        }

        int power;
        if(field.CurrentTerrain != null)
        power = (int) Math.Floor(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target) * field.CurrentTerrain.ModifyDamage(move, attacker, target));
        else
        power = (int) Math.Floor(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target));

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
        Stab=attacker.CurrentAbility.ModifyStab(Stab);

        double burn=1.0;
        if(attacker.CurrentStatus != null && attacker.CurrentStatus.ReducesPhysicalDamage)
        {
            burn=0.5;
        }
        
        double MOD2 = attacker.HeldItem !=null? attacker.HeldItem.mod2 : 1.0;

        //Calculate the damage
        int damage = attacker.Level *2 / 5 + 2;
        damage = damage * power * attackStat;
        damage /= defenseStat;
        damage /= 50;
        damage += 2;

        if(field.CurrentWeather != null) field.CurrentWeather.ModifyMoveDamage(move,attacker,target,ref damage);
        if(isCritical) damage  = ApplyModifier(damage,criticalMultiplier);

        damage = ApplyModifier(damage,random.Next(85, 101));
        damage/=100;

        if(Stab > 1.0) damage = ApplyModifier(damage, Stab);

        damage = ApplyModifier(damage, TypeEffectiveness1 * TypeEffectiveness2);

        if(burn < 1.0) damage = ApplyModifier(damage, burn);
        if(attacker.HeldItem != null) damage = ApplyModifier(damage, MOD2);// actually only LifeOrb modify here

        target.CurrentAbility.OnBeforeDamage(target,attacker,move, ref damage);
        target.HeldItem?.OnBeforeDamage(target, ref damage);
        
        return Math.Max(1, damage);
    }

    static int ApplyModifier(int damage, double mod) =>(int)Math.Floor(damage * mod);

    public static int EstimateBestDamage(Pokemon attacker, Pokemon target, BattleField field)
    {
        int bestDamage=0;

        foreach(var move in attacker.Moves){
            if(!move.HasPP || move.Category == MoveCategory.Status) continue;

            int damage = EstimateDamage(move, attacker, target, field);
            if(damage > bestDamage){
                bestDamage = damage;
            }
        }
    
        return bestDamage;
    }
}