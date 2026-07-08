using System;

namespace test_game.Graphics;

public sealed class Sprites : IDisposable
{
    private readonly GraphicsDevice _graphics;
    private SpriteBatch _spriteBatch;
    private readonly BasicEffect _effect;
    private bool _started;
    private bool _disposed;

    public Sprites(GraphicsDevice graphics)
    {
        _graphics = graphics ?? throw new ArgumentNullException(nameof(graphics));
        _spriteBatch = new SpriteBatch(graphics);
        _effect = new BasicEffect(graphics)
        {
            FogEnabled = false,
            TextureEnabled = true,
            LightingEnabled = false,
            VertexColorEnabled = true,
            View = Matrix.Identity,
            World = Matrix.Identity,
            Projection = Matrix.Identity,
        };
    }

    public void Begin(Camera camera = null, bool useTextureFiltering = false)
    {
        if (_started)
        {
            throw new InvalidOperationException("The SpriteBatch has already been started and must be ended before starting again.");
        }

        if (camera is null)
        {
            UpdateEffectMatrices();
        }
        else
        {
            _effect.View = camera.View();
            _effect.Projection = camera.Projection();
        }

        _spriteBatch.Begin(
            SpriteSortMode.BackToFront,
            BlendState.AlphaBlend,
            useTextureFiltering ? SamplerState.LinearClamp : SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone,
            _effect);
        _started = true;
    }

    public void End()
    {
        ThrowIfNotStarted();
        _spriteBatch.End();
        _started = false;
    }

    public void Draw(
        Texture2D texture,
        Rectangle destinationRect,
        Rectangle? srcRect,
        Color color,
        float rotation,
        Vector2 origin)
    {
        ThrowIfNotStarted();
        _spriteBatch.Draw(texture, destinationRect, srcRect, color, rotation, origin, SpriteEffects.FlipVertically, 0f);
    }

    public void Draw(
        Texture2D texture,
        Vector2 position,
        Rectangle? srcRect,
        Color color,
        float rotation,
        Vector2 origin,
        float scale)
    {
        ThrowIfNotStarted();
        _spriteBatch.Draw(texture, position, srcRect, color, rotation, origin, scale, SpriteEffects.FlipVertically, 0f);
    }

    public void Draw(Texture2D texture, Rectangle destinationRect, Rectangle? srcRect, Color color)
    {
        ThrowIfNotStarted();
        Draw(texture, destinationRect, srcRect, Color.White);
    }

    public void Draw(Texture2D texture, Vector2 position, Color color)
    {
        Draw(texture, position, null, color, 0f, Vector2.Zero, 1f);
    }

    private void ThrowIfNotStarted()
    {
        if (!_started)
        {
            throw new InvalidOperationException("The SpriteBatch has not yet been started but tried to end. The SpriteBatch must be started before ending or drawing.");
        }
    }

    private void UpdateEffectMatrices()
    {
        var vp = _graphics.Viewport;
        _effect.View = Matrix.Identity;
        _effect.Projection = Matrix.CreateOrthographicOffCenter(0f, vp.Width, vp.Height, 0f, 0f, 1f);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _spriteBatch?.Dispose();
        _spriteBatch = null;
        _disposed = true;
    }
}