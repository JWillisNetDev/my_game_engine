using System;

namespace test_game.Graphics;

public class Sprite
{
    public Texture2D Texture { get; protected set; }
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Scale { get; set; } = Vector2.One;
    public Vector2 Origin { get; set; }
    public Color Color { get; set; } = Color.White;

    public Sprite(Texture2D texture)
    {
        Texture = texture ?? throw new ArgumentNullException(nameof(texture));
    }

    public virtual Rectangle? GetSourceRectangle() => null;
}
