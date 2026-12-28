using System.Collections.Generic;

namespace Engine.MonoGame.Input.State
{
    public class InputSnapshot
    {
        public KeyboardContext Keyboard;
        public MouseContext Mouse;
        public Dictionary<int, GamePadContext> GamePads = [];
    }
}
