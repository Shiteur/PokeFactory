namespace PokemonGame;

internal class BattleEvents
{
    public static event Action? StateChanged;
    internal static void RaiseStateChanged() => StateChanged?.Invoke();
}
