using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia.Threading;

namespace PokeFactory.UI;

internal sealed class XInputGamepad : IDisposable
{
    public event Action<MenuCommand>? CommandReceived;

    [StructLayout(LayoutKind.Sequential)]
    private struct Gamepad
    {
        public ushort Buttons;
        public byte LeftTrigger, RightTrigger;
        public short ThumbLX, ThumbLY, ThumbRX, ThumbRY;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct State
    {
        public uint PacketNumber;
        public Gamepad Gamepad;
    }

    [DllImport("xinput1_4.dll")]
    private static extern uint XInputGetState(uint userIndex, out State state);

    private const ushort DpadUp = 0x0001, DpadDown = 0x0002, DpadLeft = 0x0004, DpadRight = 0x0008, ButtonA = 0x1000;
    private const short StickDeadZone = 16000;

    private readonly DispatcherTimer? _timer;
    private readonly Func<bool> _isWindowActive;
    private readonly Dictionary<MenuCommand, DateTime> _nextFire = new();

    public XInputGamepad(Func<bool> isWindowActive)
    {
        _isWindowActive = isWindowActive;
        if (!OperatingSystem.IsWindows()) return;     // XInput n'existe que sous Windows

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => Poll();
        _timer.Start();
    }

    private void Poll()
    {
        try
        {
            if (!_isWindowActive() || XInputGetState(0, out State s) != 0)   // 0 = manette connectée
            {
                _nextFire.Clear();
                return;
            }

            Gamepad g = s.Gamepad;
            var pressed = new HashSet<MenuCommand>();
            if ((g.Buttons & DpadUp) != 0 || g.ThumbLY > StickDeadZone) pressed.Add(MenuCommand.Up);
            if ((g.Buttons & DpadDown) != 0 || g.ThumbLY < -StickDeadZone) pressed.Add(MenuCommand.Down);
            if ((g.Buttons & DpadLeft) != 0 || g.ThumbLX < -StickDeadZone) pressed.Add(MenuCommand.Left);
            if ((g.Buttons & DpadRight) != 0 || g.ThumbLX > StickDeadZone) pressed.Add(MenuCommand.Right);
            if ((g.Buttons & ButtonA) != 0) pressed.Add(MenuCommand.Confirm);

            foreach (MenuCommand released in _nextFire.Keys.Where(c => !pressed.Contains(c)).ToList())
                _nextFire.Remove(released);

            DateTime now = DateTime.UtcNow;
            foreach (MenuCommand command in pressed)
            {
                if (!_nextFire.TryGetValue(command, out DateTime next))
                {
                    CommandReceived?.Invoke(command);                       // première pression
                    _nextFire[command] = command == MenuCommand.Confirm
                        ? DateTime.MaxValue                                 // pas de répétition sur A
                        : now.AddMilliseconds(400);
                }
                else if (now >= next)
                {
                    CommandReceived?.Invoke(command);                       // maintien : répétition
                    _nextFire[command] = now.AddMilliseconds(120);
                }
            }
        }
        catch (DllNotFoundException)
        {
            _timer?.Stop();   // XInput absent : on désactive la manette sans planter
        }
    }

    public void Dispose() => _timer?.Stop();
}