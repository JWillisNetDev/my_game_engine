using System;

using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;

using R3;

using test_game.Graphics;
using test_game.Input;
using test_game.Serialization;

namespace test_game.World;

public abstract class Entity : IDisposable
{
    public AnimationController AnimationController { get; protected set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    private bool _disposed;
    protected DisposableBag Bag;

    public Entity()
    {
    }

    public abstract void LoadContent(ContentManager contentManager);

    public abstract void Initialize(InputSystem input);

    public virtual void Update(GameTime gameTime)
    {
        AnimationController?.Update(gameTime);
    }

    public virtual void Draw(Sprites sprites)
    {
        if (AnimationController is { Sprite: { } sprite } )
        {
            sprites.Draw(sprite);
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            Bag.Dispose();
        }

        _disposed = true;
    }
}

public class PlayerCharacterEntity : Entity
{
    public override void LoadContent(ContentManager contentManager)
    {
        AnimationLoader loader = new(contentManager);
        AnimationController = loader.Load("assets/player/player-spritemap-v9", "./Content/animations/player-spritemap-v9.anim.json");
    }

    public override void Initialize(InputSystem input)
    {
        input.Keyboard.OnKeyPressed(Keys.Space).Subscribe(_ => AnimationController.Play("run")).AddTo(ref Bag);
        input.Keyboard.OnKeyPressed(Keys.Up).Subscribe(_ => AnimationController.Play("idle")).AddTo(ref Bag);
    }
}
