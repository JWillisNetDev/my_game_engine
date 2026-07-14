using System;

using Microsoft.Xna.Framework.Input;

using R3;

using test_game.Graphics;

namespace test_game.Input;

public sealed class InputSystem : IDisposable
{
    public KeyboardInputSystem Keyboard { get; } = new();
    public MouseInputSystem Mouse { get; } = new();
    private bool _disposed;

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Keyboard.Dispose();
        Mouse.Dispose();
        _disposed = true;
    }
}