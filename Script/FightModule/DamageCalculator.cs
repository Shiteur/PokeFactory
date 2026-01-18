using PokemonGame.DataModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;
namespace PokemonGame.FightModule;
static class DamageCalculator
{
    public static int CalculateDamage(Move move,Pokemon attacker, Pokemon target){
        int attackStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(attacker.Attack * StatBattleMultiplier.Get(attacker.BattleStats.AttackStage)) : (int)Math.Floor(attacker.SpeAttack * StatBattleMultiplier.Get(attacker.BattleStats.SpeAttackStage));
        int defenseStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(target.Defense * StatBattleMultiplier.Get(target.BattleStats.DefenseStage)) : (int)Math.Floor(target.SpeDefense * StatBattleMultiplier.Get(target.BattleStats.SpeDefenseStage));
        int power = (int)(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target)); 

        //Simplifed damage formula
        double Stab = attacker.Species.Type1 == move.Type || attacker.Species.Type2 == move.Type ? 1.5 : 1.0;
        double TypeEffectiveness1 = TypeChart.GetEffectivness(move.Type, target.Species.Type1);
        double TypeEffectiveness2 = TypeChart.GetEffectivness(move.Type, target.Species.Type2);
        double damage = (( ( ( (attacker.Level * 2 /5)+2 ) * power * attackStat / 50) /defenseStat) +2)* Stab * TypeEffectiveness1 * TypeEffectiveness2;
        
         return Math.Max(1, (int)Math.Floor(damage));
    }
}