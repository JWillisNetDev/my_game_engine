using System;

namespace test_game.Graphics;

public sealed class Screen
{
    public int Width { get; }
    public int Height { get; }
    public float AspectRatio { get; }
    internal Rectangle DestinationRectangle { get; private set; }
    private readonly GraphicsDevice _graphics;
    public int BackbufferWidth => _graphics.Viewport.Width;
    public int BackbufferHeight => _graphics.Viewport.Height;
    private readonly RenderTarget2D _target;
    private bool _isSet;

    public Screen(GraphicsDevice graphics, int width, int height)
    {
        _graphics = graphics ?? throw new ArgumentNullException(nameof(graphics));
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(width, 0);
        Width = width;
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(height, 0);
        Height = height;
        AspectRatio = (float)width / height;
        _target = new RenderTarget2D(graphics, width, height);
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
        _graphics.SetRenderTarget(null);
        _graphics.Clear(Color.Black);

        Rectangle destRect = CalculateDestinationRectangle();

        sprites.Begin();
        sprites.Draw(_target, destRect, null, Color.White);
        sprites.End();
    }

    private Rectangle CalculateDestinationRectangle()
    {
        var backbufferBounds = _graphics.PresentationParameters.Bounds;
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

        DestinationRectangle = new Rectangle(x, y, w, h);
        return DestinationRectangle;
    }
}