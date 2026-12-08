using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
class Team
{
    private const int MaxSize = 6;
    private bool competitiveTeam;
    public IReadOnlyList<Pokemon> Pokemons;
    public Pokemon Active{get; private set;}
    public SideConditon TeamSideCondition{get;} = new();

    public Team(IEnumerable<Pokemon> pokemons, bool competitiveTeam)
    {
        Pokemons = pokemons.ToList();
        this.competitiveTeam = competitiveTeam;

        if(Pokemons.Count == 0 || Pokemons.Count > MaxSize)throw new ArgumentException("A team must contain between 1 and 6 Pokémon.");
        Active = Pokemons[0];
        if(competitiveTeam && Pokemons.Select(p => p.Species).Distinct().Count() != Pokemons.Count()) throw new ArgumentException("Invalid team for competitive battle!");
    }

    public bool CanSwitchTo(Pokemon pokemon)
    {
        return Pokemons.Contains(pokemon) && pokemon.Pv > 0 && pokemon != Active;
    }

    public void Switch(Pokemon pokemon, Pokemon opponent, BattleField field)
    {
        if(!CanSwitchTo(pokemon)) throw new InvalidOperationException("Invalid switch!");
        Active.OnSwitchOut(); //Before the Switch reset stat

        Active = pokemon;
        BattleEvents.RaiseStateChanged();

        HazardsCenter.ApplyEntryHazards(Active, TeamSideCondition);
        Active.OnSwitchIn(opponent, field);

    }
    public void TakeHazard()
    {
        
    }

    public bool HasAlivePokemonExcept(Pokemon pokemon)
    {
        return Pokemons.Any(p => p != pokemon && p.Pv >0);
    }
    public bool HasAlivePokemon() => Pokemons.Any(p => p.Pv > 0);

    public IEnumerable<Pokemon> GetAliveExcept(Pokemon pokemon)
    {
        return Pokemons.Where(p => p != pokemon && p.Pv > 0);
    }

}