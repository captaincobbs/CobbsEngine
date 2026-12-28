using System;

namespace Engine.MonoGame.Input.State
{
    public abstract class InputContext<TE, TS> where TE: Enum where TS : struct
    {
        public abstract TS Current { get; protected set; }
        public abstract TS Previous { get; protected set; }

        public void Update(TS current)
        {
            Previous = Current;
            Current = current;
        }

        public abstract bool IsDown(TE input);
        public abstract bool IsUp(TE input);
        public abstract bool WasDown(TE input);
        public abstract bool WasUp(TE input);

        public bool IsHeld(TE input) => IsDown(input) && WasDown(input);
        public bool JustPressed(TE input) => IsDown(input) && WasUp(input);
        public bool JustReleased(TE input) => IsUp(input) && WasDown(input);
    }
}
