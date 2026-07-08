using System;

using Microsoft.Xna.Framework.Input;

using test_game.Graphics;

namespace test_game.Input;

public sealed class MyMouse
{
    private static readonly Lazy<MyMouse> _factory = new(() => new MyMouse());
    public static MyMouse Instance => _factory.Value;

    private MouseState _current;
    private MouseState _last;

    private MyMouse()
    {
        _current = _last = Mouse.GetState();
    }

    public void Update(GameTime gameTime)
    {
        _last = _current;
        _current = Mouse.GetState();
    }

    public bool IsButtonDown(MouseButton button)
    {
        return SwitchButton(button) is (ButtonState.Pressed, _);
    }

    public bool IsButtonPressed(MouseButton button)
    {
        return SwitchButton(button) == (ButtonState.Pressed, ButtonState.Released);
    }

    public bool IsButtonUp(MouseButton button)
    {
        return SwitchButton(button) is (ButtonState.Released, _);
    }

    public bool IsButtonReleased(MouseButton button)
    {
        return SwitchButton(button) is (ButtonState.Released, ButtonState.Pressed);
    }

    public Vector2 GetScreenPosition(Screen screen)
    {
        Rectangle screenRect = screen.DestinationRectangle;
        float scale = (float)screen.BackbufferWidth / screen.Width;
        Vector2 p = (_current.Position - screenRect.Location).ToVector2() / scale;
        return Vector2.Clamp(p, Vector2.Zero, new Vector2(screen.Width, screen.Height));
    }

    public Vector2 GetWorldPosition(Camera cam, Screen screen)
    {
        Vector2 screenPos = GetScreenPosition(screen);
        Vector2 center = new Vector2(screen.Width, screen.Height) / 2f;
        var worldPos = cam.Position + (screenPos - center) * (cam.Z / cam.BaseZ) * new Vector2(1, -1);
        return worldPos;
    }

    private (ButtonState Current, ButtonState Previous) SwitchButton(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => (_current.LeftButton, _last.LeftButton),
            MouseButton.Right => (_current.RightButton, _last.RightButton),
            MouseButton.Middle => (_current.MiddleButton, _current.MiddleButton),
            _ => throw new ArgumentOutOfRangeException(nameof(button)),
        };
    }

    public enum MouseButton
    {
        Left, Right, Middle,
    }
}