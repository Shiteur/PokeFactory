using PokemonGame.CoreModule;
using PokemonGame.DataModule;
using PokemonGame.StatsModule;

namespace PokemonGame.BattleModule;
static class HazardsCenter
{
    public static void ApplyEntryHazards(Pokemon pokemon, SideConditon side)
    {

        if (pokemon.HeldItem != null && pokemon.HeldItem.ImmunityHazrd())
        {
            if (side.StealthRock)
            {
                double effeciveness = TypeChart.GetEffectivness(PokemonType.Rock,pokemon.Species.Type1)*TypeChart.GetEffectivness(PokemonType.Rock,pokemon.Species.Type2);

                int damage = (int)(pokemon.MaxPv * 0.125 * effeciveness);
                pokemon.TakeDamage(Math.Max(1,damage));
            }
            if(side.Spikes > 0 && !pokemon.IsFlying())
            {
                double percent = side.Spikes switch
                {
                    1 => 0.125,
                    2 => 0.1667,
                    3 => 0.25,
                    _ => throw new Exception("Unexpected situation")
                };
                pokemon.TakeDamage((int)(pokemon.MaxPv * percent));
            }
            if(side.ToxicSpikes > 0 && !pokemon.IsToxicSpikesImmun())
            {
                if (pokemon.Species.Type1 == PokemonType.Poison || pokemon.Species.Type2 == PokemonType.Poison)
                {
                    side.ToxicSpikes = 0;
                    Console.WriteLine("The poison spikes disappeared!");
                }
            }
            if (side.StickyWeb && !pokemon.IsFlying())
            {
                pokemon.BattleStats.ChangeStage(BattleStatsType.Speed, -1);
            }
        }
    }
}