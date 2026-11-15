using System;
using Godot;

namespace game.scripts.logic
{
    public abstract class State<ProvidedStateClass> where ProvidedStateClass : State<ProvidedStateClass>
    {
        public ProvidedStateClass Next { get; set; }
        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Update(double delta) { }
        public virtual bool IsComplete => false;
    }

    public class StateMachine<ProvidedStateClass>
            where ProvidedStateClass : State<ProvidedStateClass>
    {
        public bool Paused { get; set; } = false;
        public ProvidedStateClass Current { get; private set; }
        public ProvidedStateClass Initial { get; private set; }
        public event Action<ProvidedStateClass, ProvidedStateClass> StateChanged;

        public StateMachine(ProvidedStateClass initial)
        {
            Initial = initial ?? throw new ArgumentNullException(nameof(initial));
            Current = initial ?? throw new ArgumentNullException(nameof(initial));
            Current.Enter();
        }

        public bool IsFinished => Current == null;

        public virtual bool Transition()
        {
            if (Current?.Next == null) return false;

            return ChangeState(Current.Next);
        }

        public bool ChangeState(ProvidedStateClass next)
        {
            if (next == null || next == Current) return false;

            var previous = Current;
            previous?.Exit();
            Current = next;
            Current.Enter();
            StateChanged?.Invoke(previous, Current);
            return true;
        }

        public void Update(double delta)
        {
            if (Current == null || Paused) return;

            Current.Update(delta);

            if (Current.IsComplete && !Transition())
            {
                Current.Exit();
                Current = null;
            }
        }

        public void Reset()
        {
            ChangeState(Initial);
        }
    }
}