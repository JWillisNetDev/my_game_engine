using System;
using System.Collections.Generic;

namespace test_game.Graphics;

public class SpriteAtlas : Sprite
{
    public int Index { get; private set; }
    private readonly Rectangle[] _slices = [];
    public int SliceCount => _slices.Length;

    public SpriteAtlas(Texture2D texture, Rectangle[] slices) : base(texture)
    {
        _slices = slices ?? throw new ArgumentNullException(nameof(slices));
    }

    public SpriteAtlas(Texture2D texture, int cellWidth, int cellHeight) : base(texture)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellHeight);

        int cellsX = texture.Width / cellWidth;
        int cellsY = texture.Height / cellHeight;

        _slices = new Rectangle[cellsX * cellsY];
        for (int i = 0; i < cellsX; i++)
        {
            int x = i * cellWidth;
            for (int j = 0; j < cellsY; j++)
            {
                int y = j * cellHeight;
                int index = j * cellsX + i;
                _slices[index] = new Rectangle(x, y, cellWidth, cellHeight);
            }
        }
    }

    // TODO: This could still be useful code for generating sprite-sheet cells based on cells per row.
    // public SpriteAtlas(Texture2D texture, int cellsX, int cellsY) : base(texture)
    // {
    //     ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellsX);
    //     ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cellsY);
    //     int cellW = texture.Width / cellsX;
    //     int cellH = texture.Height / cellsY;

    //     _slices = new Rectangle[cellsX * cellsY];
    //     for (int i = 0; i < cellsX; i++)
    //     {
    //         int x = cellW * i;
    //         for (int j = 0; j < cellsY; j++)
    //         {
    //             int y = cellH * j;
    //             int index = j * cellsX + i;
    //             _slices[index] = new Rectangle(x, y, cellW, cellH);
    //         }
    //     }
    // }

    public override Rectangle? GetSourceRectangle()
    {
        return _slices[Index];
    }

    public void SetIndex(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (index >= SliceCount)
        {
            throw new ArgumentOutOfRangeException(nameof(_slices), "The given index cannot be greater than the count of slices in the atlas.");
        }

        Index = index;
    }
}

public class Animation
{
    public int[] Frames { get; set; } = [];
    public int? FramesPerSecond { get; set; } = null;
    public bool Loop { get; set; }

    public Animation(int[] frames, int? fps, bool loop)
    {
        Frames = frames ?? throw new ArgumentNullException(nameof(frames));
        FramesPerSecond = fps;
        Loop = loop;
    }
}

public class AnimationController
{
    private readonly SpriteAtlas _spriteAtlas; 
    private readonly Dictionary<string, Animation> _animations = [];
    public IReadOnlyDictionary<string, Animation> Animations => _animations;
    
}