using System;

using Microsoft.Xna.Framework.Media;

namespace test_game.Graphics;

public sealed class Sprites : IDisposable
{
    private readonly GraphicsDevice _graphics;
    private SpriteBatch _spriteBatch;
    private BasicEffect _effect;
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

        RenderUtil.UpdateEffectMatrices(_effect, camera);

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

    public void Draw(Sprite sprite, Vector2 translate = default)
    {
        Draw(
            sprite.Texture,
            sprite.Position + translate,
            sprite.GetSourceRectangle(),
            sprite.Color,
            sprite.Rotation,
            sprite.Origin,
            sprite.Scale);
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
        Vector2 scale)
    {
        ThrowIfNotStarted();
        _spriteBatch.Draw(texture, position, srcRect, color, rotation, origin, scale, SpriteEffects.FlipVertically, 0f);
    }

    public void Draw(Texture2D texture, Rectangle destinationRect, Rectangle? srcRect, Color color)
    {
        ThrowIfNotStarted();
        _spriteBatch.Draw(
            texture: texture,
            destinationRectangle: destinationRect,
            sourceRectangle: srcRect,
            color: color,
            rotation: 0f,
            origin: Vector2.Zero,
            effects: SpriteEffects.FlipVertically,
            layerDepth: 0f);
    }

    public void Draw(Texture2D texture, Vector2 position, Color color)
    {
        ThrowIfNotStarted();
        _spriteBatch.Draw(
            texture,
            position,
            sourceRectangle: null,
            color,
            rotation: 0f,
            origin: Vector2.Zero,
            scale: Vector2.One,
            effects: SpriteEffects.FlipVertically,
            layerDepth: 0f);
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
        _effect?.Dispose();
        _effect = null;

        _disposed = true;
    }
}