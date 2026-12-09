using PokemonGame.CoreModule;
using PokemonGame.MoveModule;
using PokemonGame.FightModule;
using PokemonGame.StatusModule;
using PokemonGame.StatsModule;
using PokemonGame.TerrainModule;
using PokemonGame.WeatherModule;

namespace PokemonGame.DataModule;

static class MoveDatabase
{
    private static readonly Dictionary<string, Move> _moves = new();

    static MoveDatabase()
    {
        //Normal Moves
        Register(
            new Move(name:"Struggle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 50,accuracy: 100,maxPP: int.MaxValue,target: MoveTarget.random_foe,effects: new IMoveEffect[]{ new DamageEffect(), new RecoilEffect(0.25)},neverMiss:true,makesContact:true)
        );
        Register(
            new Move(name:"Tackle",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 40,accuracy: 100,maxPP: 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Scratch",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 40,accuracy: 100,maxPP: 35,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Smokescreen",type: new[]{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Accuracy, -1)}, affectUser: false)})
        );
        Register(
            new Move(name:"Tail Whip",type: new[]{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 30,target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, -1)}, affectUser: false)})
        );
        Register(
            new Move(name:"Growl",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 40, target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -1)}, affectUser: false)})
        );
        Register(
            new Move(name:"Growth",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, 1),new StatStageChange(BattleStatsType.SpeAttack, 1)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Body Slam",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 85,accuracy: 100,maxPP: 15,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatusEffect(() => new Paralysis(), luck: 10)},makesContact:true)
        );
        Register(
            new Move(name:"Rapid Spin",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 50, accuracy: 100,maxPP:40,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Speed, 1)}, affectUser: true),new RemoveVolatileStatusEffect("Seeding",true),new RemoveHazardsEffect(false)},makesContact:true)
        );
        Register(
            new Move(name:"Fake Out",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:10,target: MoveTarget.adjacent_pokemon, effects:new IMoveEffect[]{new DamageEffect{},new VolatileStatusEffect(()=> new Flinch())},priority:3,makesContact:true)
        );
        Register(
            new Move(name:"Quick Attack", type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:30,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()}, priority: 1,makesContact:true)
        );
        Register(
            new Move(name:"Extreme Speed", type: new[]{PokemonType.Normal}, category: MoveCategory.Physical,power:80,accuracy:100,maxPP:5,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect()}, priority:2,makesContact:true)
        );
        Register(
            new Move(name:"Swords Dance",type: new[]{PokemonType.Normal}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, 2)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Shell Smash",type: new[]{PokemonType.Normal}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 15, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, 2),new StatStageChange(BattleStatsType.SpeAttack, 2),new StatStageChange(BattleStatsType.Speed, 2),new StatStageChange(BattleStatsType.Defense, -1),new StatStageChange(BattleStatsType.SpeDefense, -1),}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Defense Curl",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 40, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, 1)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Hyper Beam",type: new[]{PokemonType.Normal},category: MoveCategory.Special,power: 150,accuracy: 90,maxPP: 5,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new VolatileStatusEffect(() => new Recharge())})
        );
        Register(
            new Move(name:"Giga Impact",type: new[]{PokemonType.Normal},category: MoveCategory.Physical,power: 150,accuracy: 90,maxPP: 5,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new VolatileStatusEffect(() => new Recharge())})
        );
        Register(
            new Move(name:"Swift", type: new[]{PokemonType.Normal}, category: MoveCategory.Special,power:60,accuracy:100,maxPP:20,target: MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{ new DamageEffect()}, neverMiss:true,makesContact:true)
        );
        Register(
            new Move(name:"Headbutt", type: new[]{PokemonType.Normal}, category: MoveCategory.Physical,power:70,accuracy:100,maxPP:15,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(30,new VolatileStatusEffect(()=> new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Protect",type: new []{PokemonType.Normal},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.user, effects: new IMoveEffect[]{new VolatileStatusEffect(() => new Protected())},priority:4,neverMiss:true)
        );
        Register(
            new Move(name: "Roar", type: new[] { PokemonType.Normal }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[] {new ForceSwitchEffect() }, priority: -6, neverMiss: true)
        );
        //Grass Moves
        Register(
            new Move(name:"Vine Whip",type: new[]{PokemonType.Grass},category: MoveCategory.Physical,power: 45,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),},makesContact:true)
        );
        Register(
            new Move(name:"Leech Seed",type: new[]{PokemonType.Grass},category:MoveCategory.Status,power:0,accuracy:90,maxPP:10,target:MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new VolatileStatusEffect(()=>new Seeding())})
        );
        Register(
            new Move(name: "Razor Leaf",type: new[]{PokemonType.Grass},category:MoveCategory.Physical,power:55,accuracy: 95,maxPP: 25,target: MoveTarget.adjacent_all_foe, effects: new IMoveEffect[]{ new DamageEffect()},critStage:1)
        );
        Register(
            new Move(name:"Synthesis", type:new[]{PokemonType.Grass}, category: MoveCategory.Status, power:0, accuracy: 100,maxPP: 5,target: MoveTarget.user,effects:new IMoveEffect[]{new HealEffect(0.25)},neverMiss:true)
        );
        Register(
            new Move(name:"Giga Drain", type: new[]{PokemonType.Grass},category: MoveCategory.Special,power:75,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect(),new VampiEffect(0.5)})
        );
        Register(
            new Move(name:"Energy Ball", type: new[]{PokemonType.Grass},category: MoveCategory.Special,power:90,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect(),new ChanceEffect(10,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -1)},affectUser: false))})
        );
        Register(
            new Move(name:"Seed Bomb", type: new[]{PokemonType.Grass},category: MoveCategory.Physical,power:80,accuracy:100,maxPP:15,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Solar Beam", type: new[]{PokemonType.Grass},category: MoveCategory.Special,power:120,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new VolatileStatusEffect(()=> new Charging()),new DamageEffect()})
        );
        Register(
            new Move(name:"Magical Leaf", type: new[]{PokemonType.Grass}, category: MoveCategory.Special,power:60,accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect()}, neverMiss:true,makesContact:true)
        );
        Register(
            new Move(name:"Grassy Terrain",type: new []{PokemonType.Grass},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[]{new TerrainEffect(new GrassyTerrain())},neverMiss:true)
        );
        Register(
            new Move(name: "Branch Poke", type: new[] { PokemonType.Grass }, category: MoveCategory.Physical, power: 40, accuracy: 100, maxPP: 40, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[] { new DamageEffect(), }, makesContact: true)
        );
        Register(
            new Move(name: "Wood Hammer", type: new[] { PokemonType.Grass }, category: MoveCategory.Physical, power: 120, accuracy: 100, maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[] { new RecoilDamageEffect(1 / 3) }, makesContact: true)
        );
        //Fire Moves
        Register(
            new Move(name:"Ember",type: new[]{PokemonType.Fire},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)})
        );
        Register(
            new Move(name:"Flamethrower",type: new[]{PokemonType.Fire},category: MoveCategory.Special,power: 90,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)})
        );
        Register(
            new Move(name:"Will-O-Wisp",type: new[]{PokemonType.Fire}, category: MoveCategory.Status, power: 0, accuracy: 85, maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatusEffect(() => new Burn())})
        );
        Register(
            new Move(name:"Fire Fang",type: new[]{PokemonType.Fire},category: MoveCategory.Physical,power: 65,accuracy: 95,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10),new ChanceEffect(10,new VolatileStatusEffect(()=> new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Fire Punch",type: new[]{PokemonType.Fire},category: MoveCategory.Physical,power: 75,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Burn(), luck: 10)},makesContact:true)
        );
        Register(
            new Move(name: "Sunny Day", type: new[] { PokemonType.Fire }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 5, target: MoveTarget.all_pokemon, effects: new IMoveEffect[] { new WeatherEffect(new SunWeather()) }, neverMiss: true)
        );
        //Water Moves
        Register(
            new Move(name:"Water Gun",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()})
        );
        Register(
            new Move(name:"Withdrow",type: new[]{PokemonType.Water},category: MoveCategory.Status,power: 0,accuracy: int.MaxValue,maxPP: 40,target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, 1)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Aqua Jet", type: new[]{PokemonType.Water},category: MoveCategory.Physical,power:40,accuracy:100,maxPP:30,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()}, priority: 1,makesContact:true)
        );
        Register(
            new Move(name:"Water Pulse",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 60,accuracy: 100,maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20, new VolatileStatusEffect(() => new Confusion()))})
        );
        Register(
            new Move(name:"Scald", type: new[]{PokemonType.Water},category: MoveCategory.Special, power: 80,accuracy:100, maxPP:15,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(),new StatusEffect(() => new Burn(),luck:30)})
        );
        Register(
            new Move(name:"Aqua Tail", type: new[]{PokemonType.Water},category: MoveCategory.Physical,power:90,accuracy:90,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Hydro Pump",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 110,accuracy: 80,maxPP: 5, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()})
        );
        Register(
            new Move(name:"Surf",type: new[]{PokemonType.Water},category: MoveCategory.Special,power: 90,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_all_pokemon, effects: new IMoveEffect[]{ new DamageEffect()})
        );
        Register(
            new Move(name:"Flip Turn",type:new[]{PokemonType.Water}, category:MoveCategory.Physical,power: 60, accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new SelfSwitchEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Waterfall",type: new[]{PokemonType.Water},category: MoveCategory.Physical,power: 80,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20,new VolatileStatusEffect(() => new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name: "Rain Dance", type: new[] { PokemonType.Water }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 5, target: MoveTarget.all_pokemon, effects: new IMoveEffect[] { new WeatherEffect(new RainWeather()) }, neverMiss: true)
        );
        //Electric Moves
        Register(
            new Move(name:"Thunder Wave",type: new[]{PokemonType.Electric}, category: MoveCategory.Status, power: 0, accuracy: 90, maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatusEffect(() => new Paralysis())})
        );
        Register(
            new Move(name:"Volt Switch",type:new[]{PokemonType.Electric}, category:MoveCategory.Special,power: 70, accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new SelfSwitchEffect()})
        );
        Register(
            new Move(name:"Thunder Fang",type: new[]{PokemonType.Electric},category: MoveCategory.Physical,power: 65,accuracy: 95,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 10),new ChanceEffect(10,new VolatileStatusEffect(()=> new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Thunder Punch",type: new[]{PokemonType.Electric},category: MoveCategory.Physical,power: 75,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 10)},makesContact:true)
        );
        Register(
            new Move(name:"Nuzzle",type: new[]{PokemonType.Electric},category: MoveCategory.Physical,power: 20,accuracy: 100,maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis()),},makesContact:true)
        );
        Register(
            new Move(name:"Thunder Shock",type: new[]{PokemonType.Electric},category: MoveCategory.Special,power: 40,accuracy: 100,maxPP: 30, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 10)})
        );
        Register(
            new Move(name:"Charge Beam",type: new[]{PokemonType.Electric},category: MoveCategory.Special,power: 50,accuracy: 90,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new ChanceEffect(70,new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeAttack, 1)}, affectUser: true))})
        );
        Register(
            new Move(name:"Thunderbolt",type: new[]{PokemonType.Electric},category: MoveCategory.Special,power: 90,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 10)})
        );
        Register(
            new Move(name:"Thunder",type: new[]{PokemonType.Electric},category: MoveCategory.Special,power: 110,accuracy: 70,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 30)})
        );
        Register(
            new Move(name:"Electric Terrain",type: new []{PokemonType.Electric},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[]{new TerrainEffect(new ElectricTerrain())},neverMiss:true)
        );
        //Flying Moves
        Register(
            new Move(name:"Gust",type: new[]{PokemonType.Flying}, category: MoveCategory.Special, power: 40, accuracy: 100, maxPP: 35, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Aerial Ace", type: new[]{PokemonType.Flying}, category: MoveCategory.Physical,power:60,accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect()}, neverMiss:true,makesContact:true)
        );
        Register(
            new Move(name:"Air Cutter",type: new[]{PokemonType.Flying}, category: MoveCategory.Physical, power: 60, accuracy: 95, maxPP: 25, target: MoveTarget.adjacent_foe, effects: new IMoveEffect[]{new DamageEffect()},critStage:1)
        );
        Register(
            new Move(name:"Wing Attack", type: new[]{PokemonType.Flying}, category: MoveCategory.Physical,power:60,accuracy:100,maxPP:35,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Air Slash", type: new[]{PokemonType.Flying}, category: MoveCategory.Special,power:75,accuracy:95,maxPP:15,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(30,new VolatileStatusEffect(()=> new Flinch()))})
        );
        Register(
            new Move(name:"Brave Bird", type: new[]{PokemonType.Flying}, category: MoveCategory.Physical,power:120,accuracy:100,maxPP:15,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new RecoilDamageEffect(1/3)},makesContact:true)
        );
        Register(
            new Move(name:"Hurricane",type: new[]{PokemonType.Flying},category: MoveCategory.Special,power: 110,accuracy: 70,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(30,new VolatileStatusEffect(() => new Confusion()))})
        );
        Register(
            new Move(name:"Acrobatics", type: new[]{PokemonType.Flying}, category: MoveCategory.Physical,power:55,accuracy:100,maxPP:15,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new AcrobaticsEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Defog",type: new[]{PokemonType.Flying},category: MoveCategory.Physical,power: 0, accuracy: 100,maxPP:15,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Evasion, -1)}, affectUser: false),new RemoveHazardsEffect(false),new DeletTerrainEffect()},neverMiss:true)
        );
        //Bug Moves
        Register(
            new Move(name:"U-Turn",type:new[]{PokemonType.Bug}, category:MoveCategory.Physical,power: 70, accuracy:100,maxPP:20,target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new SelfSwitchEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Leech Life", type: new[]{PokemonType.Bug},category: MoveCategory.Physical,power:80,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect(),new VampiEffect(0.5)},makesContact:true)
        );
        Register(
            new Move(name:"Bug Buzz", type: new[]{PokemonType.Bug}, category: MoveCategory.Special,power:90,accuracy:100,maxPP:10,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(10,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, 1)},affectUser:false))})
        );
        Register(
            new Move(name:"Sticky Web",type: new[]{PokemonType.Bug}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.all_foe, effects: new IMoveEffect[]{new StickyWebEffect()},neverMiss: true)
        );
        //Rock Moves
        Register(
            new Move(name:"Rock Polish",type: new[]{PokemonType.Rock}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Speed, 2)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Rock Throw",type: new[]{PokemonType.Rock}, category: MoveCategory.Physical, power: 50, accuracy: 90, maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Stone Edge",type: new[]{PokemonType.Rock}, category: MoveCategory.Physical, power: 100, accuracy: 80, maxPP: 5, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new DamageEffect()},critStage:1)
        );
        Register(
            new Move(name:"Ancient Power", type: new[]{PokemonType.Rock}, category: MoveCategory.Special,power:60,accuracy:100,maxPP:5,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(10,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, 1),new StatStageChange(BattleStatsType.Defense, 1),new StatStageChange(BattleStatsType.SpeAttack, 1),new StatStageChange(BattleStatsType.SpeDefense, 1),new StatStageChange(BattleStatsType.Speed, 1)},affectUser:true))})
        );
        Register(
            new Move(name:"Stealth Rock",type: new[]{PokemonType.Rock}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.all_foe, effects: new IMoveEffect[]{new StealthRockEffect()},neverMiss: true)
        );
        Register(
            new Move(name: "Sandstorm", type: new[] { PokemonType.Rock }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[] { new WeatherEffect(new SandstormWeather()) }, neverMiss: true)
        );
        //Ground Moves
        Register(
            new Move(name:"Mud Shot", type: new[]{PokemonType.Ground},category: MoveCategory.Special,power:55,accuracy:95,maxPP:15,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect(),new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -1)},affectUser: false)})
        );
        Register(
            new Move(name:"Bulldoze",type: new[]{PokemonType.Ground}, category: MoveCategory.Physical, power: 60, accuracy: 100, maxPP: 20, target: MoveTarget.adjacent_all_pokemon, effects: new IMoveEffect[]{new DamageEffect(),new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Speed, -1)}, affectUser: false)})
        );
        Register(
            new Move(name:"Earthquake",type: new[]{PokemonType.Ground}, category: MoveCategory.Physical, power: 100, accuracy: 100, maxPP: 10, target: MoveTarget.adjacent_all_pokemon, effects: new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Earth Power", type: new[]{PokemonType.Ground},category: MoveCategory.Special,power:90,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects:new IMoveEffect[]{new DamageEffect(),new ChanceEffect(10,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -1)},affectUser: false))})
        );
        Register(
            new Move(name:"High Horsepower",type: new[]{PokemonType.Ground}, category: MoveCategory.Physical, power: 95, accuracy: 95, maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Spikes",type: new[]{PokemonType.Ground}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.all_foe, effects: new IMoveEffect[]{new SpikesEffect()},neverMiss: true)
        );
        //Poison Moves
        Register(
            new Move(name:"Toxic",type: new[]{PokemonType.Poison}, category: MoveCategory.Status, power: 0, accuracy: 90, maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatusEffect(() => new BadlyPoisoned())})
        );
        Register(
            new Move(name: "Acid Spray", type: new[]{PokemonType.Poison},category:MoveCategory.Special,power:40,accuracy:100,maxPP:20,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(), new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -2)}, affectUser: false)})
        );
        Register(
            new Move(name: "Sludge Bomb", type: new[]{PokemonType.Poison},category:MoveCategory.Special,power:90,accuracy:100,maxPP:10,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Poison(),luck: 30)})
        );
        Register(
            new Move(name: "Sludge Wave", type: new[]{PokemonType.Poison},category:MoveCategory.Special,power:95,accuracy:100,maxPP:10,target:MoveTarget.adjacent_all_pokemon,effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Poison(),luck: 10)})
        );
        Register(
            new Move(name:"Toxic Spikes",type: new[]{PokemonType.Poison}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.all_foe, effects: new IMoveEffect[]{new ToxicSpikesEffect()},neverMiss: true)
        );
        //Psychic Moves
        Register(
            new Move(name:"Rest",type: new[]{PokemonType.Psychic},category: MoveCategory.Status,power: 0,accuracy:100,maxPP:5,target:MoveTarget.user,effects: new IMoveEffect[]{ new HealEffect(1), new CureStatusEffect(cureUser: true,force: false),new StatusEffect(()=> new Sleep(2))},neverMiss:true)
        );
        Register(
            new Move(name:"Confusion",type: new[]{PokemonType.Psychic},category: MoveCategory.Special,power: 50,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(10,new VolatileStatusEffect(() => new Confusion()))})
        );
        Register(
            new Move(name:"Psybeam",type: new[]{PokemonType.Psychic},category: MoveCategory.Special,power: 65,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(10,new VolatileStatusEffect(() => new Confusion()))})
        );
        Register(
            new Move(name:"Psychic",type: new[]{PokemonType.Psychic},category: MoveCategory.Special,power: 90,accuracy: 100,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(10,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -1)},affectUser:false))})
        );
        Register(
            new Move(name:"Hypnosis",type: new[]{PokemonType.Psychic},category: MoveCategory.Status,power: 0,accuracy:60,maxPP:20,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{  new CureStatusEffect(cureUser: false,force: false),new StatusEffect(()=> new Sleep(Random.Shared.Next(7)))})
        );
        Register(
            new Move(name:"Calm Mind",type: new[]{PokemonType.Psychic}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeAttack, 1),new StatStageChange(BattleStatsType.SpeDefense, 1),}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Psychic Terrain",type: new []{PokemonType.Psychic},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[]{new TerrainEffect(new PsychicTerrain())},neverMiss:true)
        );
        //Ghost Moves
        Register(
            new Move(name:"Shadow Ball",type: new[]{PokemonType.Ghost},category: MoveCategory.Special,power: 80,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeDefense, -1)},affectUser:false))})
        );
        //Fighting Moves
        Register(
            new Move(name:"Detect",type: new []{PokemonType.Fighting},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.user, effects: new IMoveEffect[]{new VolatileStatusEffect(() => new Protected())},priority:4,neverMiss:true)
        );
        //Ice Moves
        Register(
            new Move(name:"Ice Fang",type: new[]{PokemonType.Ice},category: MoveCategory.Physical,power: 65,accuracy: 95,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Freeze(), luck: 10),new ChanceEffect(10,new VolatileStatusEffect(()=> new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Ice Punch",type: new[]{PokemonType.Ice},category: MoveCategory.Physical,power: 75,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Freeze(), luck: 10)},makesContact:true)
        );
        Register(
            new Move(name:"Ice Beam",type: new[]{PokemonType.Ice},category: MoveCategory.Special,power: 90,accuracy: 100,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Freeze(), luck: 10)})
        );
        Register(
            new Move(name:"Blizzard",type: new[]{PokemonType.Ice},category: MoveCategory.Special,power: 110,accuracy: 70,maxPP: 5, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Freeze(), luck: 10)})
        );
        Register(
            new Move(name: "Hail", type: new[] { PokemonType.Ice }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[] { new WeatherEffect(new HailWeather()) }, neverMiss: true)
        );
        Register(
            new Move(name: "Snowstorm", type: new[] { PokemonType.Ice }, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[] { new WeatherEffect(new SnowWeather()) }, neverMiss: true)
        );
        //Dragon Moves
        Register(
            new Move(name: "Dragon Breath", type: new[]{PokemonType.Dragon},category:MoveCategory.Special,power:60,accuracy:100,maxPP:20,target:MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{ new DamageEffect(), new StatusEffect(() => new Paralysis(), luck: 30)})
        );
        Register(
            new Move(name:"Dargon Tail", type: new[]{PokemonType.Dragon}, category: MoveCategory.Physical,power:60,accuracy: 90, maxPP: 10, target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(), new ForceSwitchEffect()}, priority: -6,makesContact:true)
        );
        Register(
            new Move(name:"Dragon Dance",type: new[]{PokemonType.Dragon}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, 1),new StatStageChange(BattleStatsType.Speed, 1)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Breaking Swipe", type: new[]{PokemonType.Dragon}, category: MoveCategory.Physical,power:60,accuracy: 90, maxPP: 15, target: MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{new DamageEffect(),new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -1)},affectUser:false)},makesContact:true)
        );
        Register(
            new Move(name:"Dragon Pulse",type: new[]{PokemonType.Dragon},category: MoveCategory.Special,power: 85,accuracy: 100,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect()})
        );
        Register(
            new Move(name:"Dragon Rush",type: new[]{PokemonType.Dragon},category: MoveCategory.Physical,power: 100,accuracy: 75,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20,new VolatileStatusEffect(() => new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Twister", type: new[]{PokemonType.Dragon},category:MoveCategory.Special,power:40,accuracy:100,maxPP:20,target:MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{ new DamageEffect(), new ChanceEffect(20,new VolatileStatusEffect(() => new Flinch())) })
        );
        Register(
            new Move(name:"Outrage",type: new[]{PokemonType.Dragon},category: MoveCategory.Physical,power: 120,accuracy: 100,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new MultiTurnLockEffect(2,3,true) },makesContact:true)
        );
        //Dark Moves
        Register(
            new Move(name:"Bite",type: new[]{PokemonType.Dark},category: MoveCategory.Physical,power: 60,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(30,new VolatileStatusEffect(() => new Flinch()))},makesContact:true)
        );
        Register(
            new Move(name:"Crunch",type: new[]{PokemonType.Dark},category: MoveCategory.Physical,power: 80,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20,new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, -1)},affectUser:false))},makesContact:true)
        );
        Register(
            new Move(name:"Nasty Plot",type: new []{PokemonType.Dark},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 20, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.SpeAttack, 2)}, affectUser: true)}, neverMiss:true)
        );
        Register(
            new Move(name:"Dark Pulse",type: new[]{PokemonType.Dark},category: MoveCategory.Special,power: 80,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(20,new VolatileStatusEffect(() => new Flinch()))})
        );
        Register(
            new Move(name:"Sucker Punch",type: new[]{PokemonType.Dark},category: MoveCategory.Physical,power: 70,accuracy: 100,maxPP: 5, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new SuckerPunchEffect()},priority:1,makesContact:true)
        );
        Register(
            new Move(name:"Thief",type: new[]{PokemonType.Dark},category: MoveCategory.Physical,power: 60,accuracy: 100,maxPP: 25, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new ThiefEffect()},makesContact:true)
        );
        Register(
            new Move(name:"Knock Off",type: new[]{PokemonType.Dark},category: MoveCategory.Physical,power: 65,accuracy: 100,maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new KnockOffEffect()},makesContact:true)
        );
        //Steel Moves
        Register(
            new Move(name:"Iron Defense",type: new[]{PokemonType.Steel}, category: MoveCategory.Status, power: 0, accuracy: 100, maxPP: 15, target: MoveTarget.user, effects: new IMoveEffect[]{new StatChangeEffect(new List<StatStageChange>{new StatStageChange(BattleStatsType.Defense, 2)}, affectUser: true)},neverMiss:true)
        );
        Register(
            new Move(name:"Iron Head",type: new[]{PokemonType.Steel},category: MoveCategory.Physical,power: 80,accuracy: 100,maxPP: 15, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(),new ChanceEffect(30,new VolatileStatusEffect(() => new Flinch()))},makesContact:true)
        );
        //Fairy Moves
        Register(
            new Move(name:"Disarming Voice", type: new[]{PokemonType.Fairy}, category: MoveCategory.Special,power: 40, accuracy:100,maxPP:15,target:MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{new DamageEffect()},neverMiss:true)
        );
        Register(
            new Move(name:"Draining Kiss",type:new[]{PokemonType.Fairy}, category: MoveCategory.Special,power:50,accuracy:100,maxPP:10,target: MoveTarget.adjacent_pokemon,effects: new IMoveEffect[]{new DamageEffect(), new VampiEffect(0.75)},makesContact:true)
        );
        Register(
            new Move(name:"Play Rough",type: new[]{PokemonType.Fairy},category: MoveCategory.Physical,power: 90,accuracy: 90,maxPP: 10, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{ new DamageEffect(), new ChanceEffect(10,new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -1)}, affectUser: false))},makesContact:true)
        );
        Register(
            new Move(name:"Charm",type: new []{PokemonType.Fairy},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 20, target: MoveTarget.adjacent_pokemon, effects: new IMoveEffect[]{new StatChangeEffect( new List<StatStageChange>{new StatStageChange(BattleStatsType.Attack, -2)}, affectUser: false)})
        );
        Register(
            new Move(name:"Dazzling Gleam", type: new[]{PokemonType.Fairy}, category: MoveCategory.Special,power: 80, accuracy:100,maxPP:10,target:MoveTarget.adjacent_all_foe,effects: new IMoveEffect[]{new DamageEffect()})
        );
        Register(
            new Move(name:"Misty Terrain",type: new []{PokemonType.Fairy},category: MoveCategory.Status,power: 0,accuracy: 100,maxPP: 10, target: MoveTarget.all_pokemon, effects: new IMoveEffect[]{new TerrainEffect(new MistyTerrain())},neverMiss:true)
        );
    }

    private static void Register(Move move)
    {
        if(_moves.ContainsKey(move.Name)) throw new Exception($"Move {move.Name} already registered");

        _moves[move.Name] = move;
    }

    public static Move Get(string name)
    {
        if(!_moves.ContainsKey(name)) throw new Exception($"Move {name} not found!");

        return _moves[name].Clone();
    }
}