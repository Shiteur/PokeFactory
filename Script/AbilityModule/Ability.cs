using PokemonGame.CoreModule;

namespace PokemonGame.AbilityModule;
abstract class Ability{
    public string Name {get;}
    public string Description {get;}

    public Ability(string name, string description){
        Name = name;
        Description = description;
    }

    public virtual double ModifyDamage(Move move , Pokemon attacker, Pokemon target) => 1.0;
}