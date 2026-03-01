using PokemonGame.AbilityModule;

namespace PokemonGame.DataModule;
static class AbilityDatabase
{
    private static readonly Dictionary<string, Ability> _abilitys = new();

    static AbilityDatabase()
    {
        Register(new Overgrow());
        Register(new Blaze());
        Register(new Torrent());
        Register(new Swarm());
        Register(new Technician());
        Register(new SpeedBoost());
        Register(new Synchronise());
        Register(new ShedSkin());
        Register(new EarlyBird());
        Register(new Moody());
        Register(new Insomnia());
        Register(new VitalSpirit());
        Register(new Sturdy());
        Register(new Levitate());
        Register(new Static());
        Register(new FlameBody());
        Register(new PoisonPoint());
        Register(new RoughSkin());
        Register(new IronBarbs());
        Register(new Adaptability());
        Register(new HyperCutter());
        Register(new Intimidate());
        Register(new KeenEye());
        Register(new WeakArmor());
        Register(new Multiscale());
        Register(new PsychicSurge());
        Register(new MistySurge());
        Register(new GrassySurge());
        Register(new ElectricSurge());
        Register(new Drizzle());
        Register(new Drought());
        Register(new SandStream());
        Register(new HailWarning());
        Register(new SnowWarning());

    }

    private static void Register(Ability ability)
    {
        if(_abilitys.ContainsKey(ability.Name)) throw new Exception($"Ability {ability.Name} already registered");

       _abilitys[ability.Name] = ability;
    }

    public static Ability Get(string name) {
        if(!_abilitys.ContainsKey(name)) throw new Exception($"Ability {name} not found!");

        return _abilitys[name].Clone();
    }
}