using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using PokemonGame.FightModule;
using PokemonGame.StatsModule;

namespace PokemonGame.BattleModule;
class SingleBattle {
    private Pokemon pokemon1;
    private Pokemon pokemon2;

    private static readonly Random random = new Random();

    static readonly Move Struggle = new Move("Struggle", PokemonType.Normal, MoveCategory.Physical, 50, 100, int.MaxValue);

    public SingleBattle (Pokemon p1, Pokemon p2){
        pokemon1 = p1;
        pokemon2 = p2;
    }

    public void Start(){
        Console.WriteLine($"A {pokemon2.Nickname} appeared! I choose you, {pokemon1.Nickname}!");

        while(pokemon1.Pv > 0 && pokemon2.Pv > 0){
            BattleTurn();
        }

        Console.WriteLine(pokemon1.Pv > 0 ? $"{pokemon2.Nickname} fainted! {pokemon1.Nickname} wins!" : $"{pokemon1.Nickname} fainted! {pokemon2.Nickname} wins!");
    }

    private void BattleTurn(){
        Pokemon ActorFirst = ChooseFirstActor();
        Pokemon ActorSecond = ActorFirst == pokemon1 ? pokemon2 : pokemon1;

        AttackTurn(ActorFirst, ActorSecond);
        if(ActorSecond.Pv > 0 && ActorFirst.Pv > 0){
            AttackTurn(ActorSecond, ActorFirst);
        }
    }

    private Pokemon ChooseFirstActor(){
        int Pokmeon1Speed = (int)Math.Floor(pokemon1.Speed * StatBattleMultiplier.Get(pokemon1.BattleStats.SpeedStage));
        int Pokmeon2Speed = (int)Math.Floor(pokemon2.Speed * StatBattleMultiplier.Get(pokemon2.BattleStats.SpeedStage));
        if(Pokmeon1Speed > Pokmeon2Speed) return pokemon1;
        if(Pokmeon2Speed > Pokmeon1Speed) return pokemon2;
        return random.Next(2) == 0 ? pokemon1 : pokemon2; // Random choice on tie
    }

    private void AttackTurn(Pokemon attacker, Pokemon target){
        Move? move = null;

        if(attacker.Moves.Count == 0){
            Console.WriteLine($"{attacker.Nickname} has no moves to use!");
            return;
        }

        move = GetBestMove(attacker, target);

        if(move == null){
            Console.WriteLine($"{attacker.Nickname} has no PP left!");
            // create a struggle move 
            move = Struggle;
        }
        ActiveAttack(attacker, target, move);
        ExecuteAttack(attacker, target, move);
    }

    private void ActiveAttack(Pokemon attacker, Pokemon target, Move move){
        attacker.UseMove(move, target);
        move.UsePP();
        Console.WriteLine($"{move.Name} has {move.PP}/{move.MaxPP} PP left.");
    }

    private void ExecuteAttack(Pokemon attacker, Pokemon target, Move move)
    {
        if (move.Category == MoveCategory.Status){
            ApplyStatusMove(attacker, target, move);
        }else{
            ApplyDamageMove(attacker, target, move);
        }
    }

    private void ApplyStatusMove(Pokemon attacker, Pokemon target, Move move)
    {
        // Placeholder for status move effects
        Console.WriteLine($"{attacker.Nickname} uses {move.Name} on {target.Nickname}! But it has no effect in this simplified version.");
    }

    private void ApplyDamageMove(Pokemon attacker, Pokemon target, Move move)
    {
        int  damage = CalculateDamage(attacker, target, move);
        target.TakeDamage(damage);
        Console.WriteLine($"{target.Nickname} lost {damage} HP! Remaining HP: {target.Pv}/{target.MaxPv}");
    }

    private int CalculateDamage(Pokemon attacker, Pokemon target, Move move){
        int attackStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(attacker.Attack * StatBattleMultiplier.Get(attacker.BattleStats.AttackStage)) : (int)Math.Floor(attacker.SpeAttack * StatBattleMultiplier.Get(attacker.BattleStats.SpeAttackStage));
        int defenseStat = move.Category == MoveCategory.Physical ? (int)Math.Floor(target.Defense * StatBattleMultiplier.Get(target.BattleStats.DefenseStage)) : (int)Math.Floor(target.SpeDefense * StatBattleMultiplier.Get(target.BattleStats.SpeDefenseStage));
        int power = (int)(move.Power * attacker.CurrentAbility.ModifyDamage(move, attacker, target)); 

        int miss = random.Next(1, 101);
        int accuracy = move.Accuracy* (int)Math.Floor( StatBattleMultiplier.Get(attacker.BattleStats.AccuracyStage)  / StatBattleMultiplier.Get(target.BattleStats.EvasionStage)  );
        if(miss > accuracy){
            Console.WriteLine($"{attacker.Nickname}'s {move.Name} missed!");
            return 0;
        }

        //Simplifed damage formula
        double Stab = attacker.Species.Type1 == move.Type || attacker.Species.Type2 == move.Type ? 1.5 : 1.0;
        double TypeEffectiveness1 = TypeChart.GetEffectivness(move.Type, target.Species.Type1);
        double TypeEffectiveness2 = TypeChart.GetEffectivness(move.Type, target.Species.Type2);
        bool isCritical = CriticalHit.IsCritical();
        double criticalMultiplier = isCritical ? 1.5 : 1.0;
        if(isCritical){
            Console.WriteLine("A critical hit!");
        }
        double damage = ((( ( ( (attacker.Level * 2 /5)+2 ) * power * attackStat / 50) /defenseStat) +2)* criticalMultiplier * random.Next(85, 101)/100)* Stab * TypeEffectiveness1 * TypeEffectiveness2;
        
        return Math.Max(1, (int)Math.Floor(damage));
    }

    public Move? GetBestMove(Pokemon attacker, Pokemon target){
        DamageResult? bestDamageCalcul = null;

        foreach(var move in attacker.Moves){
            if(!move.HasPP || move.Category == MoveCategory.Status) continue;

            int damage = DamageCalculator.CalculateDamage(move, attacker, target);
            if(bestDamageCalcul == null || damage > bestDamageCalcul.damage){
                bestDamageCalcul = new DamageResult(move, damage);
            }
        }

        return bestDamageCalcul?.move;
    }
}