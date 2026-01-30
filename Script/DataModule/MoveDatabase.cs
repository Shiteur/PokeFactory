using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.FightModule;
using PokemonGame.StatusModule;
using PokemonGame.StatsModule;

namespace PokemonGame.DataModule;

static class MoveDatabase
{
    private static readonly Dictionary<string, Move> moves = new()
    {
        ["Struggle"]= new Move(name:"Struggle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 50,accuracy: 100,maxPP: int.MaxValue,target: MoveTarget.random_foe,effects: new IMoveEffect[]{ new DamageEffect(), new RecoilEffect(0.25)}),
        ["Tackle"] = new Move(name:"Tackle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 40,accuracy: 100,maxPP: 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Vine Whip"] = new Move(name:"Vine Whip",type: new[]{PokemonType.Grass},category: MoveCategory.Physical,power: 45,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Ember"] = new Move(name:"Ember",type: new[]{PokemonType.Fire},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)}),
        ["Water Gun"] = new Move(name:"Water Gun",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Body Slam"] = new Move(name:"Body Slam",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 85,accuracy: 100,maxPP: 15,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatusEffect(() => new Paralysis(), luck: 10)}),
        ["Growl"] = new Move(name:"Growl",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 40, target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -1)}, affectUser: false)}),
        ["Leech Seed"] = new Move(name:"Leech Seed",type: new[]{PokemonType.Grass},category:MoveCategory.Status,power:0,accuracy:90,maxPP:10,target:MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new VolatileStatusEffect(()=>new Seeding())}),
        ["Razor Leaf"] = new Move(name: "Razor Leaf",type: new[]{PokemonType.Grass},category:MoveCategory.Physical,power:55,accuracy: 95,maxPP: 25,target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{ new DamageEffect()}),
    };

    public static Move Get(string name)
    {
        if(!moves.ContainsKey(name)) throw new Exception($"Move {name} not found!");

        return moves[name].Clone();
    }
}