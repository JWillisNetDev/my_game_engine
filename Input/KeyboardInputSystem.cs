using System;
using System.Diagnostics;

using Microsoft.Xna.Framework.Input;

using R3;

using test_game.Graphics;

namespace test_game.Input;

public sealed class KeyboardInputSystem : IDisposable
{
    private readonly record struct KeyboardFrame(KeyboardState Previous, KeyboardState Current);

    private KeyboardState _current;
    private KeyboardState _last;
    private readonly Subject<KeyboardFrame> _keys = new();
    private readonly IDisposable _loop;
    private bool _disposed;
    
    public KeyboardInputSystem()
    {
        _current = _last = Keyboard.GetState();

        _loop = Observable.EveryUpdate().Subscribe(_ =>
        {
            _last = _current;
            _current = Keyboard.GetState();
            _keys.OnNext(new KeyboardFrame(_last, _current));
        });
    }

    public bool IsKeyDown(Keys key) => _current.IsKeyDown(key);
    public bool IsKeyUp(Keys key) => _current.IsKeyUp(key);

    public Observable<Unit> OnKeyPressed(Keys key)
        => _keys.Where(kb => kb.Previous.IsKeyUp(key) && kb.Current.IsKeyDown(key)).Select(_ => Unit.Default);
    
    public Observable<Unit> OnKeyReleased(Keys key)
        => _keys.Where(kb => kb.Previous.IsKeyDown(key) && kb.Current.IsKeyUp(key)).Select(_ => Unit.Default);
    
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _keys.Dispose();
        _loop.Dispose();
        _disposed = true;
    }
}

public sealed class MouseInputSystem : IDisposable
{
    private readonly record struct MouseFrame(MouseState Previous, MouseState Current);

    private enum MouseButtons
    {
        LeftButton, MiddleButton, RightButton,
    }

    private MouseState _current;
    private MouseState _last;
    private readonly Subject<MouseFrame> _mouse = new();
    private readonly IDisposable _loop;
    private bool _disposed;

    public MouseInputSystem()
    {
        _current = _last = Mouse.GetState();

        _loop = Observable.EveryUpdate().Subscribe(_ =>
        {
            _last = _current;
            _current = Mouse.GetState();
            _mouse.OnNext(new MouseFrame(_last, _current));
        });
    }

    public Observable<Point> Point => _mouse.Select(m => m.Current.Position);
    public Observable<Vector2> Position => _mouse.Select(m => m.Current.Position.ToVector2());

    private static readonly (ButtonState, ButtonState) IsOnPressed = (ButtonState.Released, ButtonState.Pressed);
    private static readonly (ButtonState, ButtonState) IsOnReleased = (ButtonState.Pressed, ButtonState.Released);

    public Observable<Point> OnLeftButtonPressed()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.LeftButton) == IsOnPressed).Select(m => m.Current.Position);

    public Observable<Point> OnLeftButtonReleased()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.LeftButton) == IsOnReleased).Select(m => m.Current.Position);

    public Observable<Unit> OnRightButtonPressed()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.RightButton) == IsOnPressed).Select(_ => Unit.Default);

    public Observable<Unit> OnRightButtonReleased()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.RightButton) == IsOnReleased).Select(_ => Unit.Default);

    public Observable<Unit> OnMiddleButtonPressed()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.MiddleButton) == IsOnPressed).Select(_ => Unit.Default);
    
    public Observable<Unit> OnMiddleButtonReleased()
        => _mouse.Where(m => GetMouseButtonFrame(MouseButtons.MiddleButton) == IsOnReleased).Select(_ => Unit.Default);

    public Vector2 GetScreenPosition(Screen screen)
    {
        Rectangle screenRect = screen.DestinationRectangle.CurrentValue;
        float scale = screen.ScreenScale;
        Vector2 mouseScreenPoint = (_current.Position - screenRect.Location).ToVector2() / scale;
        return Vector2.Clamp(mouseScreenPoint, Vector2.Zero, new Vector2(screen.Width, screen.Height));
    }

    public Vector2 GetWorldPosition(Screen screen, Camera camera)
    {
        Vector2 screenPos = GetScreenPosition(screen);
        Vector2 center = new Vector2(screen.Width, screen.Height) / 2f;
        return camera.Position + (screenPos - center) * (camera.Z / camera.BaseZ);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _mouse.Dispose();
        _loop.Dispose();
        _disposed = true;
    }

    private (ButtonState Previous, ButtonState Current) GetMouseButtonFrame(MouseButtons button)
    {
        return button switch
        {
            MouseButtons.LeftButton => (_last.LeftButton, _current.LeftButton),
            MouseButtons.MiddleButton => (_last.MiddleButton, _current.MiddleButton),
            MouseButtons.RightButton => (_last.RightButton, _current.RightButton),
            _ => throw new UnreachableException(),
        };
    }
}
