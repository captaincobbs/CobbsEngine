using System.Collections.Generic;

using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input
{
    public class ActionBindings
    {
        public Dictionary<string, BindingInputs[]> Bindings = [];
    }

    public class BindingInputs
    {
        public Keys[] Keyboard = [];
        public GamePadInput[] GamePad = [];
        public MouseInput[] Mouse = [];
    }
}
