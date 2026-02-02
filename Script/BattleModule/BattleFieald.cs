using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
class BattleField
{
    public Team team1{get;}
    public Team team2{get;}

    Pokemon pokemon1 => team1.Active;
    Pokemon pokemon2 => team2.Active;

    public BattleField(Team team1, Team team2)
    {
        this.team1=team1;
        this.team2=team2;
    }

    public IEnumerable<Pokemon> GetOpponent(Pokemon pokemon)
    {
        if(pokemon == team1.Active) yield return team2.Active;
        if(pokemon == team2.Active) yield return team1.Active;

        throw new ArgumentException("Pokemon is not active on the battlefield");
    }

    public IEnumerable<Pokemon> GetAllies(Pokemon pokemon)
    {
        yield return pokemon;
    }
}