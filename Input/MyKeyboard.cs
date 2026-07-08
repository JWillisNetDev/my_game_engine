using System;

using Microsoft.Xna.Framework.Input;

namespace test_game.Input;

public sealed class MyKeyboard
{
    private static readonly Lazy<MyKeyboard> _factory = new(() => new MyKeyboard());
    public static MyKeyboard Instance => _factory.Value;
    
    private KeyboardState _current;
    private KeyboardState _last;

    private MyKeyboard()
    {
        _current = _last = Keyboard.GetState();
    }

    public void Update(GameTime gameTime)
    {
        _last = _current;
        _current = Keyboard.GetState();
        // TODO: Also handle long-presses, tapping, etc?
    }

    public bool IsKeyDown(Keys keys) => _current.IsKeyDown(keys);

    public bool IsKeyPressed(Keys keys) => _current.IsKeyDown(keys) && _last.IsKeyUp(keys);

    public bool IsKeyUp(Keys keys) => _current.IsKeyUp(keys);
    
    public bool IsKeyReleased(Keys keys) => _current.IsKeyUp(keys) && _last.IsKeyDown(keys);
}
