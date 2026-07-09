using System;

namespace test_game.Graphics;

public class Animation
{
    public int[] Frames { get; set; } = [];
    public double FramesPerSecond { get; set; }
    public bool Loop { get; set; }

    public Animation(int[] frames, int fps, bool loop)
    {
        Frames = frames ?? throw new ArgumentNullException(nameof(frames));
        FramesPerSecond = fps;
        Loop = loop;
    }
}
