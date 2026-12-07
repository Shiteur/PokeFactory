using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.WeatherModule;
class SnowWeather : IWeatherEffect
{
    public string Name => "Snow";
    public void OnStart(BattleField field)=>Console.WriteLine("It started to snow!");
    public void OnEnd(BattleField field)=> Console.WriteLine("The snow stopped.");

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
    public void OnEndTurn(Pokemon pokemon, BattleField field){}
    public bool PreventStatus(StatusPrototype status) => false;
    public void ModifyChargeMove(Move move, ref bool skipChargeTurn) { }
    public void ModifyStatBoostMove(Move move, ref int atkStages, ref int spaStages) { }
    public void ModifyStats(Pokemon pokemon, ref int defense, ref int spDefense)
    {
        if (pokemon.IsType(PokemonType.Ice))
            spDefense = (int)(defense * 1.5);
    }
}