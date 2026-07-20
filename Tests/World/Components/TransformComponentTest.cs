using Microsoft.Xna.Framework;

using test_game.World;
using test_game.World.Components;

namespace Tests.World.Components;

public class TransformComponentTests
{
    [Fact]
    public void GetTranslationMatrix()
    {
        Entity testEntity = new();
        TransformComponent sut = new(testEntity);
        Vector2 testVector = new(25f, 25f);
        Matrix expected = Matrix.CreateTranslation(new Vector3(testVector, 0f));
        sut.SetPosition(testVector);

        Matrix actual = sut.GetTranslationMatrix();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTranslationMatrix_WithParent()
    {
        Vector2 testVector = new(25f, 25f);
        Entity testEntity = new();
        TransformComponent parent = new(testEntity);
        parent.SetPosition(testVector);

        Vector2 otherVector = new(50f, 50f);
        Entity otherEntity = new();
        TransformComponent sut = new(otherEntity);
        sut.SetPosition(otherVector);
        sut.Parent.Value = parent;

        Matrix expected = Matrix.CreateTranslation(new Vector3(otherVector, 0f)) * Matrix.CreateTranslation(new Vector3(testVector, 0f));
        Matrix actual = sut.GetTranslationMatrix();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTranslationMatrix_DetectsLoops()
    {
        
        Vector2 testVector = new(25f, 25f);
        Entity testEntity = new();
        TransformComponent parent = new(testEntity);
        parent.SetPosition(testVector);

        Vector2 otherVector = new(50f, 50f);
        Entity otherEntity = new();
        TransformComponent sut = new(otherEntity);
        sut.SetPosition(otherVector);
        sut.Parent.Value = parent;
        
        // Intentionally create a loop (this is bad practice)
        parent.Parent.Value = sut;

        Matrix expected = Matrix.CreateTranslation(new Vector3(otherVector, 0f)) * Matrix.CreateTranslation(new Vector3(testVector, 0f));
        Matrix actual = sut.GetTranslationMatrix();

        Assert.Equal(expected, actual);
    }
}