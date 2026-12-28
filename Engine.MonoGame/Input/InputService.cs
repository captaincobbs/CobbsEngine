using System.Collections.Generic;

using Engine.Core.Services.Attributes;
using Engine.MonoGame.Input.State;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input
{
    [RegisterService(typeof(IInputService))]
    // Support polling & events
    public sealed class InputService
    {
        private readonly InputSnapshot Snapshot;
        private readonly InputSettings Settings;


        ActionMapState[] Maps;

        public InputService(InputSettings settings, HashSet<int> _players)
        {
            Settings = settings;
            Snapshot = new();
            UpdateState();
        }

        public void Update(GameTime gameTime, bool isFocused)
        {
            UpdateState();
        }

        private void UpdateState()
        {
            Snapshot.Keyboard.Update(Keyboard.GetState());
            Snapshot.Mouse.Update(Mouse.GetState());
            foreach (int player in Snapshot.GamePads.Keys)
            {
                Snapshot.GamePads[player].Update(GamePad.GetState(player));
            }
        }

        public void FindAction(string actionName)
        {

        }

        public static void SetMousePosition(int x, int y) => Mouse.SetPosition(x, y);
        public static void SetMousePosition(Point point) => Mouse.SetPosition(point.X, point.Y);
        public static void SetCursor(MouseCursor cursor) => Mouse.SetCursor(cursor);
        public static void SetVibration(float amount, int player) => GamePad.SetVibration(player, amount, amount);
        public static void SetVibration(float left, float right, int player) => GamePad.SetVibration(player, left, right);
        public static void SetVibration(float leftM, float rightM, float leftT, float rightT, int player) => GamePad.SetVibration(player, leftM, rightM, leftT, rightT);
    }
}
