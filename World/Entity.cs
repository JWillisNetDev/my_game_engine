using test_game.Graphics;

namespace test_game.World;

public class Entity
{
    public Sprite Sprite { get; set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }

    public Entity(Sprite sprite = null)
    {
        Sprite = sprite;
    }

    public virtual void Update(GameTime gameTime)
    {
    }

    public virtual void Draw(Sprites sprites)
    {
        if (Sprite is { } sprite)
        {
            sprites.Draw(sprite);
        }
    }
}

public class CharacterEntity : Entity
{
    
}