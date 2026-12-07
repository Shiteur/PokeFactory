using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.MoveModule;
class WeatherEffect : IMoveEffect
{
    private readonly IWeatherEffect weather;
    public WeatherEffect(IWeatherEffect weatherEffect)
    {
        weather =weatherEffect;
    }
    public void Apply(Pokemon user, IEnumerable<Pokemon> targets, Move move, BattleField field)
    {
        int count=5;
        if(user.HeldItem != null) count+=user.HeldItem.ModifiWeatherTrun(weather);
        field.SetWeather(weather,count);
    }
}