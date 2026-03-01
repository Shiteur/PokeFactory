using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.WeatherModule;
class RainWeather : IWeatherEffect
{
    public string Name => "Rain";
    public void OnStart(BattleField field)=>Console.WriteLine("It started to rain!");
    public void OnEnd(BattleField field)=> Console.WriteLine("The rain stopped.");

    public void ModifyMoveDamage(Move move, Pokemon attacker, Pokemon defender, ref int damage)
    {
        if(move.Type.Contains(PokemonType.Water)) damage = (int)Math.Floor(damage * 1.5);
        if(move.Type.Contains(PokemonType.Fire)) damage = (int)Math.Floor(damage * 0.5);
        if(move.Name == "Solar Beam" || move.Name=="Solar Blade") damage = (int)Math.Floor(damage * 0.5);
        
    }
    public void ModifyAccuracy(Move move, Pokemon attacker, Pokemon defender, ref int accuracy, ref bool neverMiss)
    {
        if(move.Name == "Thunder" || move.Name=="Hurricane") neverMiss = true;
    }
    public void ModifyHealingMove(Move move, Pokemon user, ref int healAmount)
    {
        if (move.Name is "Moonlight" or "Synthesis" or "Morning Sun")
            healAmount = user.MaxPv / 4;
    }
    public void OnEndTurn(Pokemon pokemon, BattleField battleField){}
    public bool PreventStatus(StatusPrototype status) => false;
    public void ModifyChargeMove(Move move, ref bool skipChargeTurn) {}
    public void ModifyStatBoostMove(Move move, ref int atkStages, ref int spaStages) {}
    public void ModifyStats(Pokemon pokemon, ref int defense, ref int spDefense) {}
}   