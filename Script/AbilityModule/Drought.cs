using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.AbilityModule;
class Drought : Ability
{
    public Drought() : base("Drought","Turns the sunlight harsh when the Pokémon enters a battle."){}

    public override Ability Clone() => new Drought();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        IWeatherEffect weather = new SunWeather();
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }

}