using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.AbilityModule;
class HailWarning : Ability
{
    public HailWarning() : base("Hail Warning","The Pokémon summons a hailstorm when it enters a battle."){}

    public override Ability Clone() => new HailWarning();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        IWeatherEffect weather = new HailWeather();
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }

}