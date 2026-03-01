using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.WeatherModule;
class SunWeather : IWeatherEffect
{
    public string Name => "Harsh Sunlight";
    public void OnStart(BattleField field)=>Console.WriteLine("The sunlight turned harsh!");
    public void OnEnd(BattleField field)=> Console.WriteLine("The harsh sunlight faded.");

    public void ModifyMoveDamage(Move move, Pokemon attacker, Pokemon defender, ref int damage)
    {
        if (move.Type.Contains(PokemonType.Fire))damage = (int)Math.Floor(damage * 1.5);

        else if (move.Type.Contains(PokemonType.Water))
        {
            if (move.Name == "Hydro Steam")damage = (int)Math.Floor(damage * 1.5);
            else damage = (int)Math.Floor(damage * 0.5);
        }
    }
    public void ModifyAccuracy(Move move, Pokemon attacker, Pokemon defender, ref int accuracy, ref bool neverMiss)
    {
        if(move.Name == "Thunder"|| move.Name=="Hurricane") accuracy = 50;
    }
    public void ModifyHealingMove(Move move, Pokemon user, ref int healAmount)
    {
        if (move.Name is "Moonlight" or "Synthesis" or "Morning Sun")
            healAmount = user.MaxPv * 2 / 3;
    }
    public void ModifyChargeMove(Move move, ref bool skipChargeTurn)
    {
        if (move.Name == "Solar Beam" || move.Name == "Solar Blade")
            skipChargeTurn = true;
    }
    public void ModifyStatBoostMove(Move move, ref int atkStages, ref int spaStages)
    {
        if (move.Name == "Growth")
        {
            atkStages = 2;
            spaStages = 2;
        }
    }
    public void OnEndTurn(Pokemon pokemon, BattleField battleField){}
    public void ModifyStats(Pokemon pokemon, ref int defense, ref int spDefense) {}
    public bool PreventStatus(StatusPrototype status) => status is Freeze;
}   