using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.WeatherModule;
class HailWeather : IWeatherEffect
{
    public string Name => "Hail";
    public void OnStart(BattleField field)=>Console.WriteLine("It started to hail!");
    public void OnEnd(BattleField field)=> Console.WriteLine("The hail stopped.");

    public void ModifyMoveDamage(Move move, Pokemon attacker, Pokemon defender, ref int damage)
    {
        if(move.Name == "Solar Beam" || move.Name=="Solar Blade") damage = (int)Math.Floor(damage * 0.5); 
    }
    public void ModifyAccuracy(Move move, Pokemon attacker, Pokemon defender, ref int accuracy, ref bool neverMiss)
    {
        if(move.Name == "Blizzard") neverMiss = true;
    }
    public void ModifyHealingMove(Move move, Pokemon user, ref int healAmount)
    {
        if (move.Name is "Moonlight" or "Synthesis" or "Morning Sun")
            healAmount = user.MaxPv / 4;
    }
    public void OnEndTurn(Pokemon pokemon, BattleField field)
    {
        if(!pokemon.IsType(PokemonType.Ice))  pokemon.TakeDamage(pokemon.MaxPv / 16);
    }
    public bool PreventStatus(StatusPrototype status) => false;
    public void ModifyChargeMove(Move move, ref bool skipChargeTurn) { }
    public void ModifyStatBoostMove(Move move, ref int atkStages, ref int spaStages) { }
    public void ModifyStats(Pokemon pokemon, ref int defense, ref int spDefense){}
}