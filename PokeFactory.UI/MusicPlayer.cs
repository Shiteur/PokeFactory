using System;
using System.IO;
using Avalonia.Platform;
using SoundFlow.Abstracts;
using SoundFlow.Backends.MiniAudio;
using SoundFlow.Components;
using SoundFlow.Enums;
using SoundFlow.Providers;

namespace PokeFactory.UI;

internal sealed class MusicPlayer : IDisposable
{
    private MiniAudioEngine? _engine;
    private SoundPlayer? _current;
    private bool _unavailable;

    public void Play(string fileName)
    {
        Stop();
        if (_unavailable) return;
        try
        {
            _engine ??= new MiniAudioEngine(44100, Capability.Playback);

            // Le fichier est une ressource de l'application : on la copie en mémoire
            var data = new MemoryStream();
            using (Stream resource = AssetLoader.Open(new Uri($"avares://PokeFactory.UI/Assets/Music/{fileName}")))
                resource.CopyTo(data);
            data.Position = 0;

            var player = new SoundPlayer(new StreamDataProvider(data)) { IsLooping = true };
            Mixer.Master.AddComponent(player);
            player.Play();
            _current = player;
        }
        catch (Exception ex)
        {
            // Pas de son plutôt qu'un jeu qui plante
            _unavailable = true;
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "music.log"), $"{DateTime.Now:T} {ex}\n\n");
        }
    }

    public void Stop()
    {
        if (_current == null) return;
        _current.Stop();
        Mixer.Master.RemoveComponent(_current);
        _current = null;
    }

    public void Dispose()
    {
        Stop();
        _engine?.Dispose();
    }
}