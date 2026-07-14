using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;

using test_game.Graphics;
using test_game.Input;
using test_game.Serialization;

namespace test_game.World;

public abstract class Entity
{
    public AnimationController AnimationController { get; protected set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }

    public Entity()
    {
    }

    public abstract void LoadContent(ContentManager contentManager);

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
}

public class PlayerCharacterEntity : Entity
{
    public override void LoadContent(ContentManager contentManager)
    {
        AnimationLoader loader = new(contentManager);
        AnimationController = loader.Load("assets/player/player-spritemap-v9", "./Content/animations/player-spritemap-v9.anim.json");
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        MyKeyboard kb = MyKeyboard.Instance;
        if (kb.IsKeyPressed(Keys.Space))
        {
            AnimationController.Play("run");
        }
        if (kb.IsKeyPressed(Keys.Up))
        {
            AnimationController.Play("idle");
        }
    }
}