using PokemonGame.CoreModule;
using PokemonGame.BattleModule;
using PokemonGame.MoveModule;
using PokemonGame.StatusModule;

namespace PokemonGame.WeatherModule;
interface IWeatherEffect
{
    string Name {get;}
    void OnStart(BattleField  field);
    void OnEnd(BattleField field);
    void OnEndTurn(Pokemon pokemon, BattleField field);
    void ModifyMoveDamage(Move move, Pokemon attacker, Pokemon defender, ref int damage);
    void ModifyAccuracy(Move move, Pokemon attacker, Pokemon defender, ref int accuracy, ref bool cannotMiss);
    bool PreventStatus(StatusPrototype status);
    void ModifyHealingMove(Move move, Pokemon user, ref int healAmount);
    void ModifyChargeMove(Move move, ref bool skipChargeTurn);
    void ModifyStatBoostMove(Move move, ref int atkStages, ref int spaStages);
    void ModifyStats(Pokemon pokemon, ref int defense, ref int spDefense);
}