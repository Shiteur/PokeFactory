using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.AbilityModule;
class SnowWarning : Ability
{
    public SnowWarning() : base("Snow Warning","The Pokémon makes it snow when it enters a battle."){}

    public override Ability Clone() => new SnowWarning();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        IWeatherEffect weather = new SnowWeather();
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }

}