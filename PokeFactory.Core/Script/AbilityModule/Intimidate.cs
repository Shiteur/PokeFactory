using PokemonGame.BattleModule;
using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.AbilityModule;
class Intimidate : Ability
{
    public Intimidate() : base("Intimidate","When the Pokémon enters in battle, it intimidates opposing Pokémon and makes ther cower, lowering their Attack stats."){}

    public override Ability Clone() => new Intimidate();

    public override void OnSwitchIn(Pokemon holder, Pokemon ennemi, BattleField field)
    {
        ennemi.BattleStats.ChangeStage(BattleStatsType.Attack, -1);
        Console.WriteLine($"{ennemi.Nickname}'s Attack fell!");
    }
}