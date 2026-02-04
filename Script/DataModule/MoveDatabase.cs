using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.FightModule;
using PokemonGame.StatusModule;
using PokemonGame.StatsModule;

namespace PokemonGame.DataModule;

static class MoveDatabase
{
    private static readonly Dictionary<string, Move> _moves = new()
    {
        ["Struggle"]= new Move(name:"Struggle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 50,accuracy: 100,maxPP: int.MaxValue,target: MoveTarget.random_foe,effects: new IMoveEffect[]{ new DamageEffect(), new RecoilEffect(0.25)},neverMiss:true,makesContact:true),
        ["Tackle"] = new Move(name:"Tackle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 40,accuracy: 100,maxPP: 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true),
        ["Scratch"] = new Move(name:"Scratch",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 40,accuracy: 100,maxPP: 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true),
        ["Smokescreen"] = new Move(name:"Smokescreen",type: new[]{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Accuracy, -1)}, affectUser: false)}),
        ["Tail Whip"] = new Move(name:"Tail Whip",type: new[]{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 30,target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, -1)}, affectUser: false)}),
        ["Vine Whip"] = new Move(name:"Vine Whip",type: new[]{PokemonType.Grass},category: MoveCategory.Physical,power: 45,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true),
        ["Ember"] = new Move(name:"Ember",type: new[]{PokemonType.Fire},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)}),
        ["Water Gun"] = new Move(name:"Water Gun",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()}),
        ["Body Slam"] = new Move(name:"Body Slam",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 85,accuracy: 100,maxPP: 15,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatusEffect(() => new Paralysis(), luck: 10)},makesContact:true),
        ["Growl"] = new Move(name:"Growl",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 40, target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -1)}, affectUser: false)}),
        ["Leech Seed"] = new Move(name:"Leech Seed",type: new[]{PokemonType.Grass},category:MoveCategory.Status,power:0,accuracy:90,maxPP:10,target:MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new VolatileStatusEffect(()=>new Seeding())}),
        ["Razor Leaf"] = new Move(name: "Razor Leaf",type: new[]{PokemonType.Grass},category:MoveCategory.Physical,power:55,accuracy: 95,maxPP: 25,target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{ new DamageEffect()},critStage:1),
        ["Dragon Breath"]= new Move(name: "Dragon Breath", type: new[]{PokemonType.Dragon},category:MoveCategory.Special,power:60,accuracy:100,maxPP:20,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 30)}),
        ["Withdrow"] = new Move(name:"Withdrow",type: new[]{PokemonType.Water},category: MoveCategory.Status,power: 0,accuracy: int.MaxValue,maxPP: 40,target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, 1)}, affectUser: true)},neverMiss:true),
        ["Rapid Spin"] = new Move(name:"Rapid Spin",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 50, accuracy: 100,maxPP:100,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Speed, 1)}, affectUser: true)},makesContact:true),
        ["Fake Out"]= new Move(name:"Fake Out",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:10,target: MoveTarget.adjacent_pokemon, effects:new IMoveEffect[]{new DamageEffect{},new VolatileStatusEffect(()=> new Flinch())},priority:3,makesContact:true),
        ["Aqua Jet"]= new Move(name:"Aqua Jet", type: new[]{PokemonType.Water},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:30,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()}, priority: 1,makesContact:true),
        ["Quick Attack"]= new Move(name:"Quick Attack", type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:30,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()}, priority: 1,makesContact:true),
        ["Extreme Speed"]= new Move(name:"Extreme Speed", type: new[]{PokemonType.Normal}, category: MoveCategory.Physical,power:80,accuracy:100,maxPP:5,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect()}, priority:2,makesContact:true),
        ["Scald"]= new Move(name:"Scald", type: new[]{PokemonType.Water},category: MoveCategory.Special, power: 80,accuracy:100, maxPP:15,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(),new StatusEffect(() => new Burn(),luck:30)}),
        ["Rest"]= new Move(name:"Rest",type: new[]{PokemonType.Psychic},category: MoveCategory.Status,power: 0,accuracy:100,maxPP:5,target:MoveTarget.user,effects: new IMoveEffect[]{ new HealEffect(1), new CureStatusEffect(cureUser: true,force: false),new StatusEffect(()=> new Sleep(2))}),
        ["Thunder Wave"]= new Move(name:"Thunder Wave",type: new[]{PokemonType.Electric}, category: MoveCategory.Status, power: 0, accuracy: 90, maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatusEffect(() => new Paralysis())}),
        ["U-Turn"] = new Move(name:"U-Turn",type:new[]{PokemonType.Bug}, category:MoveCategory.Physical,power: 70, accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new SelfSwitchEffect()},makesContact:true),
        ["Volt Switch"] = new Move(name:"Volt Switch",type:new[]{PokemonType.Electric}, category:MoveCategory.Special,power: 70, accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new SelfSwitchEffect()}),
        ["Dragon Tail"]= new Move(name:"Dargon Tail", type: new[]{PokemonType.Dragon}, category: MoveCategory.Physical,power:60,accuracy: 90, maxPP: 10, target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(), new ForceSwitchEffect()}, priority: -6,makesContact:true),

        ["Disarming Voice"] = new Move(name:"Disarming Voice", type: new[]{PokemonType.Fairy}, category: MoveCategory.Special,power: 40, accuracy:100,maxPP:15,target:MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{new DamageEffect()},neverMiss:true),
        ["Draining Kiss"]= new Move(name:"Draining Kiss",type:new[]{PokemonType.Fairy}, category: MoveCategory.Special,power:50,accuracy:100,maxPP:10,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(), new HealEffect(0.75,true)},makesContact:true),
    };

    public static Move Get(string name)
    {
        if(!_moves.ContainsKey(name)) throw new Exception($"Move {name} not found!");

        return _moves[name].Clone();
    }
}