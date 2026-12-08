namespace PokemonGame;

public static class Journal
{
    public static event Action<string>? Message;
    public static void Log(string texte) => Message?.Invoke(texte);
}