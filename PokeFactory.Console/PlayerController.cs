using PokemonGame.CoreModule;
using PokemonGame.DataModule;

namespace PokemonGame.BattleModule;
class PlayerController : IBattleController
{
    public string Name{get;}
    public Team Team{get;}

    public PlayerController(string name,Team team)
    {
        Name=name;
        Team=team;
    }
    public Task<BattleAction> ChooseAction(BattleField field)
    {
        BattleAction? battleAction=null;
        while(battleAction== null)
        {
            Pokemon ennemi = field.GetOpponent(Team.Active).First();
            Console.WriteLine("Select your Action!");
            Console.WriteLine("1) for Attack");
            Console.WriteLine("2) for Switch with another pokémon!");
            Console.WriteLine($"Opponant {ennemi.Nickname} level {ennemi.Level} has {ennemi.Pv}/{ennemi.MaxPv}");
            Console.WriteLine($"{Team.Active.Nickname} level {Team.Active.Level} has {Team.Active.Pv}/{Team.Active.MaxPv}");
            Console.WriteLine($"");

            if (!int.TryParse(Console.ReadLine(), out int choose)) continue;

            if (choose == 1)
            {
                battleAction=ChooseAttackAction(Team.Active);
            }else if (choose == 2)
            {
                battleAction=ChooseSwitchAction(Team);
            }
        }
        return Task.FromResult(battleAction);
    }

    private BattleAction? ChooseAttackAction(Pokemon pokemon)
    {
        if (!pokemon.HasAnyMoveWithPP())
        {
            Console.WriteLine($"{pokemon.Nickname} has no PP left!");
            Console.WriteLine($"{pokemon.Nickname} is forced to use Struggle!");
            return new AttackAction(pokemon, MoveDatabase.Get("Struggle"));
        }
        
        Console.WriteLine($"Move of {pokemon.Nickname}");
        for(int i=0; i< pokemon.Moves.Count; i++)
        {
            var attack= pokemon.Moves[i];
            if(attack.HasPP)
            Console.WriteLine($"{i}) Name:{attack.Name} Type:{attack.Type.First()} Category:{attack.Category} PP:{attack.PP}/{attack.MaxPP}");
        }

        if (!int.TryParse(Console.ReadLine(), out int move)) return null;
        if(move <0 || move >= pokemon.Moves.Count) return null;

        var moveChoose = pokemon.Moves[move];
        if(!moveChoose.HasPP)
        {
            Console.WriteLine("This move has no PP left!");
            return null;
        }
        
        bool moveOk=true;
        pokemon.HeldItem?.OnBeforeMove(pokemon,moveChoose,ref moveOk);
        if (!moveOk)
        {
            Console.WriteLine("Invalid move selection!");
            return null;
        }
        pokemon.SelectMove=moveChoose;
        return new AttackAction(pokemon,moveChoose);
    }
    private BattleAction? ChooseSwitchAction(Team team)
    {
        Console.WriteLine("Select the new Pokémon!");
        for(int i=0; i < team.Pokemons.Count; i++)
        {
            var pokemon = team.Pokemons[i];
            Console.WriteLine($"{i}) Name:{pokemon.Nickname} Lvl:{pokemon.Level} Pv:{pokemon.Pv}/{pokemon.MaxPv}");
        }
        
        if (!int.TryParse(Console.ReadLine(), out int poke)) return null;

        if(poke <0 || poke >= team.Pokemons.Count || team.Active == team.Pokemons[poke] || team.Pokemons[poke].Pv <= 0) return null;

        return new SwitchAction(team.Active, team, team.Pokemons[poke]);
    }

    public Task<Pokemon> ChooseSwitch(Team team, Pokemon current)
    {
        while (true)
        {
            Console.WriteLine("Choose a Pokémon to switch to:");

            for (int i = 0; i < team.Pokemons.Count; i++)
            {
                var p = team.Pokemons[i];
                if (p != current && p.Pv > 0) Console.WriteLine($"{i}) Name:{p.Nickname} Lvl:{p.Level} Pv:{p.Pv}/{p.MaxPv}");
            }

            if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
            if (choice < 0 || choice >= team.Pokemons.Count) continue;

            var selected = team.Pokemons[choice];
            if (selected != current && selected.Pv > 0)
                return Task.FromResult(selected);
        }
    }
}