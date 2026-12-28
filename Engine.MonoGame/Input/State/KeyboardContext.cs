using System.Linq;

using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input.State
{
    public class KeyboardContext : InputContext<Keys, KeyboardState>
    {
        public override KeyboardState Current { get; protected set; }
        public override KeyboardState Previous { get; protected set; }
        private readonly InputSettings _settings;

        public KeyboardContext(ref InputSettings settings, KeyboardState current, KeyboardState previous = default)
        {
            _settings = settings;
            Current = current;
            Previous = previous;
        }

        public override bool IsDown(Keys key) => Current.IsKeyDown(key);
        public override bool IsUp(Keys key) => Current.IsKeyUp(key);
        public override bool WasDown(Keys key) => Previous.IsKeyDown(key);
        public override bool WasUp(Keys key) => Previous.IsKeyUp(key);

        public bool IsSomethingDown() => Current.GetPressedKeyCount() > 0;
        public bool WasSomethingDown() => Previous.GetPressedKeyCount() > 0;
        public bool WasSomethingPressed() => Previous.GetPressedKeys().Except(Current.GetPressedKeys()).Any();
    }
}
