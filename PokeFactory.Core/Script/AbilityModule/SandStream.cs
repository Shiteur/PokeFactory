using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.AbilityModule;
class SandStream : Ability
{
    public SandStream() : base("Sand Stream","The Pokémon summons a sandstrom when it enters a battle."){}

    public override Ability Clone() => new SandStream();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        int count=5;
        IWeatherEffect weather = new SandstormWeather();
        if(holder.HeldItem != null) count+=holder.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }

}