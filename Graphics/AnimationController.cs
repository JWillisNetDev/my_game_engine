using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace test_game.Graphics;

public class AnimationController
{
    public bool Active { get; set; } = false;
    private readonly SpriteAtlas _spriteAtlas;
    public Sprite Sprite => _spriteAtlas;
    private readonly Dictionary<string, Animation> _animations;
    public IReadOnlyDictionary<string, Animation> Animations => _animations;
    private string _activeAnimationKey;
    private int _activeAnimationFrameIndex;
    private double _nextFrameTime;
    private double _lastGameTime;

    internal AnimationController(SpriteAtlas spriteAtlas, Dictionary<string, Animation> animations)
    {
        _spriteAtlas = spriteAtlas ?? throw new ArgumentNullException(nameof(spriteAtlas));
        _animations = animations ?? throw new ArgumentNullException(nameof(animations));
    }

    public void Update(GameTime gameTime)
    {
        _lastGameTime = gameTime.TotalGameTime.TotalSeconds;

        // TODO The active animation should be cached and updated on change.
        if (!Active || !TryGetActiveAnimation(out Animation anim) || anim.Frames.Length == 1)
        {
            return;
        }

        if (_lastGameTime >= _nextFrameTime)
        {
            _activeAnimationFrameIndex++;
            if (_activeAnimationFrameIndex >= anim.Frames.Length)
            {
                if (!anim.Loop)
                {
                    Active = false;
                    return;
                }
                _activeAnimationFrameIndex = 0;
            }

            int frameIndex = anim.Frames[_activeAnimationFrameIndex];
            _spriteAtlas.SetIndex(frameIndex);
            _nextFrameTime = _lastGameTime + (1 / anim.FramesPerSecond);
        }
    }

    public void Play(string animationKey)
    {
        _activeAnimationKey = animationKey;
        if (!TryGetActiveAnimation(out Animation anim))
        {
            throw new KeyNotFoundException();
        }

        _activeAnimationFrameIndex = 0;
        _spriteAtlas.SetIndex(_activeAnimationFrameIndex);
        _nextFrameTime = _lastGameTime + (1 / anim.FramesPerSecond);
        Active = true;
    }

    private bool TryGetActiveAnimation([NotNullWhen(true)] out Animation animation)
    {
        return _animations.TryGetValue(_activeAnimationKey, out animation);
    }
}