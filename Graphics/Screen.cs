using System;

using R3;

namespace test_game.Graphics;

public sealed class Screen : IDisposable
{
    private readonly GraphicsDevice _graphics;
    private readonly GameWindow _window;
    public int Width { get; }
    public int Height { get; }
    public float AspectRatio { get; }
    public float ScreenScale { get; private set; }
    private readonly RenderTarget2D _target;
    private readonly ReactiveProperty<Rectangle> _destination;
    public ReadOnlyReactiveProperty<Rectangle> DestinationRectangle => _destination;
    private bool _isSet;
    private readonly IDisposable _sub;
    private bool _disposed;

    public Screen(GraphicsDevice graphics, GameWindow window, int width, int height)
    {
        _graphics = graphics ?? throw new ArgumentNullException(nameof(graphics));
        _window = window ?? throw new ArgumentNullException(nameof(window));
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(width, 0);
        Width = width;
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(height, 0);
        Height = height;
        AspectRatio = (float)width / height;
        _target = new RenderTarget2D(graphics, width, height);
        _destination = new ReactiveProperty<Rectangle>(CalculateDestinationRectangle());
        _sub = Observable.FromEvent<EventHandler<EventArgs>, EventArgs>(
                h => (s, e) => h(e),
                h => _window.ClientSizeChanged += h,
                h => _window.ClientSizeChanged -= h)
            .Subscribe(_ => _destination.Value = CalculateDestinationRectangle());
    }

    public void Set()
    {
        if (_isSet)
        {
            throw new InvalidOperationException("The Screen has already been set. It must be unset before it can be set again.");
        }

        _graphics.SetRenderTarget(_target);
        _isSet = true;
    }

    public void Unset()
    {
        if (!_isSet)
        {
            throw new InvalidOperationException("The Screen is not set yet. It must be set before it can be unset.");
        }

        _graphics.SetRenderTarget(null);
        _isSet = false;
    }

    public void Present(Sprites sprites)
    {
        if (_isSet)
        {
            throw new InvalidOperationException("The Screen is currently set. It must first be unset before it can be presented.");
        }

        _graphics.Clear(Color.Black);

        sprites.Begin();
        sprites.Draw(_target, _destination.Value, null, Color.White);
        sprites.End();
    }

    private Rectangle CalculateDestinationRectangle()
    {
        var backbufferBounds = _window.ClientBounds;
        ScreenScale = (float)backbufferBounds.Width / Width;
        float backbufferAspect = (float)backbufferBounds.Width / backbufferBounds.Height;

        int x = 0, y = 0, w = backbufferBounds.Width, h = backbufferBounds.Height;

        if (backbufferAspect > AspectRatio)
        {
            // The window is WIDER than the target -> pillarbox
            w = (int)(h * AspectRatio);
            x = (backbufferBounds.Width - w) / 2;

        }
        else if (backbufferAspect < AspectRatio)
        {
            // The window is TALLER than the target -> letterbox
            h = (int)(w / AspectRatio);
            y = (backbufferBounds.Height - h) / 2;
        }

        return new Rectangle(x, y, w, h);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        
        _sub.Dispose();
        _disposed = true;
    }
}