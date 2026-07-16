
using System;

using R3;

using test_game;
using test_game.Graphics;
using test_game.Input;
using test_game.World;

public abstract class Component
{
    public bool Enabled { get; set; }
    protected Entity Entity { get; private set; }
    protected InputSystem Input { get; }

    protected Component(Entity entity, InputSystem input)
    {
        Entity = entity ?? throw new ArgumentNullException(nameof(entity));
        Input = input ?? throw new ArgumentNullException(nameof(input));
    }

    public virtual void Initialize()
    {
    }

    public virtual void Update(GameTime gameTime)
    {
    }

    public virtual void PostUpdate(GameTime gameTime)
    {
    }

    public virtual void Draw(GameTime gameTime, Sprites sprites)
    {
    }
}

public partial class PlayerControllerComponent : Component
{
    [Reactive(10f)]
    public partial ReadOnlyReactiveProperty<float> Speed { get; }

    public PlayerControllerComponent(Entity entity, InputSystem input) : base(entity, input)
    {
    }

    
}