using PokemonGame.CoreModule;
using PokemonGame.StatsModule;

namespace PokemonGame.AbilityModule;
class Moody : Ability
{
    public Moody() : base("Moody","Every turn, one of the Pokémon's stats will be boosted sharply but another stat will be lowered."){}

    public override Ability Clone() => new Moody();

    private static readonly Random random = new();

    public override void OnTurnEnd(Pokemon pokemon)
    {
        var stats = BattleStatLists.MoodyEligibleStats;

        var upStat = stats[random.Next(stats.Length)];

        BattleStatsType downStat;
        do
        {
            downStat = stats[random.Next(stats.Length)];
        }while( downStat== upStat);

        pokemon.BattleStats.ChangeStage(upStat, 2);
        pokemon.BattleStats.ChangeStage(downStat, -1);

        Console.WriteLine($"{pokemon.Nickname}'s {upStat} rose sharply!");
        Console.WriteLine($"{pokemon.Nickname}'s {downStat} fell");
    }

}