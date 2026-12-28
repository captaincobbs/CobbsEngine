using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input
{
    public class KeyboardLayout
    {
        /// <summary>Layout name</summary>
        public string Layout { get; set; } = string.Empty;
        /// <summary>SDL keyboard ID</summary>
        public string ID { get; set; } = string.Empty;
        /// <summary>Key to coordinate mappings</summary>
        public LayoutKey[] Keys { get; set; } = [];
    }

    public class LayoutKey
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public Keys Key { get; set; }
    }
}
