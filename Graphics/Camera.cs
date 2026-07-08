using System;

namespace test_game.Graphics;

public class Camera
{
    private const float MinZ = 1f;
    private const float MaxZ = 2048f;
    private readonly Screen _screen;
    public Vector2 Position { get; set; }
    public float FieldOfView { get; set; } = MathHelper.PiOver2;
    public float Z { get; set; }
    public float BaseZ { get; }
    
    public float Zoom => BaseZ / Z;

    public Camera(Screen screen)
    {
        _screen = screen ?? throw new ArgumentNullException(nameof(screen));
        Z = BaseZ = CalculateBaseZ();
    }

    public Matrix GetView()
    {
        return Matrix.CreateLookAt(new Vector3(Position, Z), new Vector3(Position, 0f), Vector3.Up);
    }

    public Matrix GetProjection()
    {
        return Matrix.CreatePerspectiveFieldOfView(FieldOfView, _screen.AspectRatio, MinZ, MaxZ);
    }

    private float CalculateBaseZ()
    {
        return 0.5f * _screen.Height / MathF.Tan(0.5f * FieldOfView);
    }
}