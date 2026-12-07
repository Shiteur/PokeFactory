using PokemonGame.ItemModule;

namespace PokemonGame.DataModule;
static class ItemDatabase
{
    private readonly static Dictionary<string,IHeldItem> _items= new();

    static ItemDatabase()
    {
        Register(new Leftovers());
        Register(new LifeOrb());
        Register(new FocusSash());
        Register(new AssaultVest());
        Register(new ChoiceBand());
        Register(new ChoiceScarf());
        Register(new ChoiceSpecs());
        Register(new OranBerry());
        Register(new SitrusBerry());
        Register(new LumBerry());
        Register(new AspearBerry());
        Register(new ChestoBerry());
        Register(new CheriBerry());
        Register(new PechaBerry());
        Register(new PersimBerry());
        Register(new RawstBerry());
        Register(new HeavyDutyBoots());
        Register(new ShellBell());
        Register(new TerrainExtender());
        Register(new HeatRock());
        Register(new DampRock());
        Register(new SmoothRock());
        Register(new IcyRock());
}

    private static void Register(IHeldItem item)
    {
        if(_items.ContainsKey(item.Name)) throw new Exception($"Item {item.Name} already registered");

       _items[item.Name] = item;
    }
    

    public static IHeldItem Get(string name) {
        if(!_items.ContainsKey(name)) throw new Exception($"Ability {name} not found!");

        return _items[name].Clone();
    }
}