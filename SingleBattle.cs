class SingleBattle {
    private Pokemon pokemon1;
    private Pokemon pokemon2;

    private static readonly Random random = new Random();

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
        if(pokemon1.Speed > pokemon2.Speed) return pokemon1;
        if(pokemon2.Speed > pokemon1.Speed) return pokemon2;
        return random.Next(2) == 0 ? pokemon1 : pokemon2; // Random choice on tie
    }

    private void AttackTurn(Pokemon attacker, Pokemon target){
        int index=0;
        Move move =attacker.Moves[index++]; // For simplicity, always use the first move

        while (!move.HasPP && index < attacker.Moves.Count)
        {
            move = attacker.Moves[index++];
        }

        if(!move.HasPP){
            Console.WriteLine($"{attacker.Nickname} has no PP left!");
            // create a struggle move 

        }
        else{
            attacker.UseMove(move, target);
            if (move.Category == MoveCategory.Status)
            {
                Console.WriteLine($"{attacker.Nickname} uses {move.Name} on {target.Nickname}! But it has no effect in this simplified version.");
            }
            else{
                int  damage = CalculateDamage(attacker, target, move);
                target.TakeDamage(damage);
                Console.WriteLine($"{target.Nickname} lost {damage} HP! Remaining HP: {target.Pv}/{target.MaxPv}");
            }
        }
    }
    private int CalculateDamage(Pokemon attacker, Pokemon target, Move move){
        int attackStat = move.Category == MoveCategory.Physical ? attacker.Attack : attacker.SpeAttack;
        int defenseStat = move.Category == MoveCategory.Physical ? target.Defense : target.SpeDefense;

        int miss = random.Next(1, 101);
        if(miss > move.Accuracy){
            Console.WriteLine($"{attacker.Nickname}'s {move.Name} missed!");
            return 0;
        }

        //Simplifed damage formula
        return Math.Max(1, ( ( ( (attacker.Level * 2 /5)+2 ) * move.Power * attackStat / 50) /defenseStat));
    }

    
}