using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

using R3;

namespace test_game.Graphics;

public class AnimationController : IDisposable
{
    public bool Active { get; set; }
    private readonly SpriteAtlas _spriteAtlas;
    public Sprite Sprite => _spriteAtlas;
    private readonly Dictionary<string, Animation> _animations;
    public IReadOnlyDictionary<string, Animation> Animations => _animations;
    public string ActiveAnimation { get; private set; }
    private int _frameIndex;

    private readonly ReactiveProperty<int> _currentFrame = new(0);
    public ReadOnlyReactiveProperty<int> CurrentFrame => _currentFrame;

    private readonly Subject<string> _onComplete = new();
    public Observable<string> OnComplete => _onComplete;

    protected DisposableBag Bag;
    private IDisposable _playback;
    private bool _disposed;

    public AnimationController(SpriteAtlas sprite, Dictionary<string, Animation> animations)
    {
        _spriteAtlas = sprite ?? throw new ArgumentNullException(nameof(sprite));
        _animations = animations ?? throw new ArgumentNullException(nameof(animations));
    }

    public void Play(string animationKey)
    {
        if (!_animations.TryGetValue(animationKey, out Animation anim))
        {
            throw new KeyNotFoundException($"No animation by key {animationKey} could be found.");
        }

        _playback?.Dispose();
        ActiveAnimation = animationKey;
        _frameIndex = 0;
        SetFrame(anim);
        Active = true;

        if (anim.Frames.Length == 1 || anim.FramesPerSecond <= 0)
        {
            return;
        }

        _playback = Observable
            .Interval(TimeSpan.FromSeconds(1.0 / anim.FramesPerSecond))
            .Subscribe(_ => Advance(anim));
    }

    public void Stop()
    {
        _playback?.Dispose();
        _playback = null;
        Active = false;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Advance(Animation anim)
    {
        _frameIndex++;
        if (_frameIndex >= anim.Frames.Length)
        {
            if (!anim.Loop)
            {
                Stop();
                _onComplete.OnNext(ActiveAnimation);
                return;
            }
            _frameIndex = 0;
        }
        SetFrame(anim);
    }

    private void SetFrame(Animation anim)
    {
        int atlasIndex = anim.Frames[_frameIndex];
        _spriteAtlas.SetIndex(atlasIndex);
        _currentFrame.Value = _frameIndex;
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
            _currentFrame.Dispose();
            _onComplete.Dispose();
            _playback?.Dispose();
        }

        _disposed = true;
    }
}

// PLACEHOLDER : describes the state for AnimationController.
// Should be used for events (OnStateEnter, OnStateLeave)
// Also implement equality for game logic
public abstract class AnimationState
{
    
}