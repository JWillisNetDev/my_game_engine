using System;
using System.Collections.Generic;

using R3;

namespace test_game.Graphics;

public sealed class AnimationStateMachine : IDisposable
{
    private readonly AnimationController _controller;
    private string _state;
    private DisposableBag _bag;
    private bool _disposed;

    public AnimationStateMachine(AnimationController controller, string initial)
    {
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
        Enter(initial);
    }

    public AnimationStateMachine When<T>(string from, Observable<T> trigger, string to)
    {
        trigger.Subscribe(_ =>
            {
                if ((from is null || _state == from) && _state != to)
                {
                    Enter(to);
                }
            })
            .AddTo(ref _bag);
        return this;
    }

    public AnimationStateMachine WhenAny<T>(Observable<T> trigger, string to) => When(null, trigger, to);

    public AnimationStateMachine WhenDone(string from, string to) => When(from, _controller.OnComplete.Where(k => k == from), to);

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _bag.Dispose();
        _disposed = true;
    }
    
    private void Enter(string state)
    {
        _state = state;
        _controller.Play(state);
    }
}