using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.FightModule;
using PokemonGame.StatusModule;

namespace PokemonGame.DataModule;

static class MoveDatabase
{
    private static readonly Dictionary<string, Move> moves = new()
    {
        ["Struggle"]= new Move("Struggle", new[]{PokemonType.Normal}, MoveCategory.Physical, 50, 100, int.MaxValue,target: MoveTarget.random_foe,effects: new IMoveEffect[]{ new DamageEffect(), new RecoilEffect(0.25)}),
        ["Tackle"] = new Move("Tackle",new[]{PokemonType.Normal}, MoveCategory.Physical, 40, 100, 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Vine Whip"] = new Move("Vine Whip", new[]{PokemonType.Grass}, MoveCategory.Physical, 45, 100, 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Ember"] = new Move("Ember", new[]{PokemonType.Fire},MoveCategory.Special, 40, 100, 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)}),
        ["Water Gun"] = new Move("Water Gun", new[]{PokemonType.Water},MoveCategory.Special, 40, 100, 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Body Slam"] = new Move("Body Slam",new[]{PokemonType.Normal}, MoveCategory.Physical, 85, 100, 15,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatusEffect(() => new Paralysis(), luck: 10)})
    };

    public static Move Get(string name)
    {
        if(!moves.ContainsKey(name)) throw new Exception($"Move {name} not found!");

        return moves[name].Clone();
    }
}