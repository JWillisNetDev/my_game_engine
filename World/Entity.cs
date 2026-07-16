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
    public AnimationStateMachine AnimationStateMachine { get; protected set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    private bool _disposed;
    protected DisposableBag Bag;

    public Entity()
    {
    }

    public virtual void LoadContent(ContentManager contentManager)
    {
    }

    public virtual void Initialize(InputSystem input)
    {
    }

    public virtual void Update(GameTime gameTime, InputSystem input)
    {
    }

    public virtual void Draw(Sprites sprites)
    {
        if (AnimationController is { Sprite: { } sprite } )
        {
            sprites.Draw(sprite, Position);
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
    public float Speed { get; set; } = 2.5f;

    private readonly ReactiveProperty<Vector2> _velocity = new();
    public ReadOnlyReactiveProperty<Vector2> Velocity => _velocity;

    public override void LoadContent(ContentManager contentManager)
    {
        AnimationLoader loader = new(contentManager);
        AnimationController = loader.Load("assets/player/player-spritemap-v9", "./Content/animations/player-spritemap-v9.anim.json");
    }

    public override void Initialize(InputSystem input)
    {
        // AnimationStateMachine = new AnimationStateMachine(AnimationController, "idle")
        //     .Watch(Velocity)
        //     .When("idle", () => Velocity.CurrentValue != Vector2.Zero, "run")
        //     .When("run", () => Velocity.CurrentValue == Vector2.Zero, "idle");

        input.Keyboard.OnKeyPressed(Keys.Space).Subscribe(_ => AnimationController.Play("run")).AddTo(ref Bag);
        input.Keyboard.OnKeyPressed(Keys.Up).Subscribe(_ => AnimationController.Play("idle")).AddTo(ref Bag);
        input.Keyboard.OnKeyPressed(Keys.Down).Subscribe(_ => AnimationController.Play("attack")).AddTo(ref Bag);
        AnimationController.OnComplete.Where(anim => anim == "attack").Subscribe(_ => AnimationController.Play("idle")).AddTo(ref Bag);
    }

    public override void Update(GameTime gameTime, InputSystem input)
    {
        base.Update(gameTime, input);

        Vector2 vel = Vector2.Zero;
        if (input.Keyboard.IsKeyDown(Keys.Right))
        {
            vel = Vector2.UnitX;
        }
        else if (input.Keyboard.IsKeyDown(Keys.Left))
        {
            vel = -Vector2.UnitX;
        }
        
        _velocity.Value = vel * Speed;
        Position += _velocity.Value;
    }
}
