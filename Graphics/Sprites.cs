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

    public void Draw(Texture2D tx, Vector2 pos, float rot, Vector2 origin, Color color)
    {
        ThrowIfNotStarted();
    }

    private void ThrowIfNotStarted()
    {
        if (!_started)
        {
            throw new InvalidOperationException("The SpriteBatch has not yet been started but tried to end. The SpriteBatch must be started before ending or drawing.");
        }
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