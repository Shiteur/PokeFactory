using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.AbilityModule;
class Drizzle : Ability
{
    public Drizzle() : base("Drizzle","The Pokémon makes it rain when it enters a battle."){}

    public override Ability Clone() => new Drizzle();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        IWeatherEffect weather = new RainWeather();
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }

}