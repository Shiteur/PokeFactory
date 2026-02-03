using PokemonGame.CoreModule;
namespace PokemonGame.BattleModule;
class Team
{
    private const int MaxSize = 6;
    private bool competitiveTeam;
    public IReadOnlyList<Pokemon> _pokemons;
    public Pokemon Active{get; private set;}

    public Team(IEnumerable<Pokemon> pokemons, bool competitiveTeam)
    {
        _pokemons = pokemons.ToList();
        this.competitiveTeam = competitiveTeam;

        if(_pokemons.Count == 0 || _pokemons.Count > MaxSize)throw new ArgumentException("A team must contain between 1 and 6 Pokémon.");
        Active = _pokemons[0];
        if(competitiveTeam && _pokemons.Select(p => p.Species).Distinct().Count() != _pokemons.Count()) throw new ArgumentException("Invalid team for competitive battle!");
    }

    public bool CanSwitchTo(Pokemon pokemon)
    {
        return _pokemons.Contains(pokemon) && pokemon.Pv > 0 && pokemon != Active;
    }

    public void Switch(Pokemon pokemon)
    {
        if(!CanSwitchTo(pokemon)) throw new InvalidOperationException("Invalid switch!");

        Active = pokemon;
    }

    public bool HasAlivePokemonExcept(Pokemon pokemon)
    {
        return _pokemons.Any(p => p != pokemon && p.Pv >0);
    }

    public IEnumerable<Pokemon> GetAliveExcept(Pokemon pokemon)
    {
        return _pokemons.Where(p => p != pokemon && p.Pv > 0);
    }

}