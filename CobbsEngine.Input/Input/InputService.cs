using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Xna.Framework.Input;

namespace CobbsEngine.Input.Input
{
    // Use SDL to determine keyboard layout
    public class InputService : IInputService
    {
        private readonly MouseState? PreviousMouseState;
        private readonly MouseState MouseState;
        private readonly KeyboardState? PreviousKeyboardState;
        private readonly KeyboardState KeyboardState;
        private readonly Dictionary<int, GamePadState>? PreviousGamePadState;
        private readonly Dictionary<int, GamePadState> GamePadStates;
        private readonly InputSettings Settings;
        public HashSet<int> Players { get; } = [];

        public InputService(InputSettings settings, HashSet<int> _players)
        {
            Settings = settings;

            PreviousMouseState = null;
            PreviousKeyboardState = null;
            PreviousGamePadState = null;

            MouseState = Mouse.GetState();
            KeyboardState = Keyboard.GetState();

            AddPlayers(_players);
        }

        public bool AddPlayer(int index)
        {
            bool output = Players.Add(index);
            if (output)
            {
                UpdatePlayers();
            }

            return output;
        }

        public bool AddPlayers(HashSet<int> indices)
        {
            bool anyChanged = false;
            bool anyFailed = false;
            foreach (int player in indices)
            {
                bool succeeded = Players.Add(player);
                anyChanged |= succeeded;
                anyFailed |= !succeeded;
            }

            if (anyChanged) { UpdatePlayers(); }
            return !anyFailed;
        }

        public bool RemovePlayer(int index) => Players.Remove(index);
        public bool RemovePlayers(HashSet<int> indices)
        {
            bool anyChanged = false;
            bool anyFailed = false;
            foreach (int player in indices)
            {
                bool succeeded = Players.Remove(player);
                anyChanged |= succeeded;
                anyFailed |= !succeeded;
            }

            if (anyChanged) { UpdatePlayers(); }
            return !anyFailed;
        }

        private void UpdatePlayers()
        {
            // Stop tracking gamepads removed
            foreach (int toRemove in GamePadStates.Keys.Where(v => !Players.Contains(v)))
            {
                GamePadStates.Remove(toRemove);
            }

            // Add new gamepads to list to track
            foreach (int player in Players)
            {
                GamePadStates.TryAdd(player, GamePad.GetState(player));
            }
        }


        #region Mouse
        public bool IsPressed(MouseButton button)
        {
            return button switch
            {
                MouseButton.LeftButton => MouseState.LeftButton == ButtonState.Pressed,
                MouseButton.RightButton => MouseState.RightButton == ButtonState.Pressed,
                MouseButton.MiddleButton => MouseState.MiddleButton == ButtonState.Pressed,
                MouseButton.XButton1 => MouseState.XButton1 == ButtonState.Pressed,
                MouseButton.XButton2 => MouseState.XButton2 == ButtonState.Pressed,
                MouseButton.ScrollUp => IsScrolling(ScrollDirection.Up),
                MouseButton.ScrollDown => IsScrolling(ScrollDirection.Down),
                MouseButton.ScrollLeft => IsScrolling(ScrollDirection.Left),
                MouseButton.ScrollRight => IsScrolling(ScrollDirection.Right),
                _ => false
            };
        }
        public bool WasPressed(MouseButton button)
        {
            return button switch
            {
                MouseButton.LeftButton => PreviousMouseState?.LeftButton == ButtonState.Pressed,
                MouseButton.RightButton => PreviousMouseState?.RightButton == ButtonState.Pressed,
                MouseButton.MiddleButton => PreviousMouseState?.MiddleButton == ButtonState.Pressed,
                MouseButton.XButton1 => PreviousMouseState?.XButton1 == ButtonState.Pressed,
                MouseButton.XButton2 => PreviousMouseState?.XButton2 == ButtonState.Pressed,
                MouseButton.ScrollUp => WasScrolling(ScrollDirection.Up),
                MouseButton.ScrollDown => WasScrolling(ScrollDirection.Down),
                MouseButton.ScrollLeft => WasScrolling(ScrollDirection.Left),
                MouseButton.ScrollRight => WasScrolling(ScrollDirection.Right),
                _ => false
            };
        }

        public bool IsScrolling(ScrollDirection direction)
        {
            return direction switch
            {
                ScrollDirection.Left => MouseState.HorizontalScrollWheelValue <= -Settings.HorizontalScrollThreshold,
                ScrollDirection.Right => MouseState.HorizontalScrollWheelValue >= Settings.HorizontalScrollThreshold,
                ScrollDirection.Up => MouseState.ScrollWheelValue >= Settings.VerticalScrollThreshold,
                ScrollDirection.Down => MouseState.ScrollWheelValue <= -Settings.VerticalScrollThreshold,
                _ => false
            };
        }

        public bool WasScrolling(ScrollDirection direction)
        {
            return direction switch
            {
                ScrollDirection.Left => PreviousMouseState?.HorizontalScrollWheelValue <= -Settings.HorizontalScrollThreshold,
                ScrollDirection.Right => PreviousMouseState?.HorizontalScrollWheelValue >= Settings.HorizontalScrollThreshold,
                ScrollDirection.Up => PreviousMouseState?.ScrollWheelValue >= Settings.VerticalScrollThreshold,
                ScrollDirection.Down => PreviousMouseState?.ScrollWheelValue <= -Settings.VerticalScrollThreshold,
                _ => false
            };
        }

        public float VerticalScrollValue => Math.Abs(MouseState.ScrollWheelValue) >= Settings.VerticalScrollThreshold ? MathF.CopySign(Settings.VerticalScrollDelta, MouseState.ScrollWheelValue) : 0f;
        public float HorizontalScrollValue => Math.Abs(MouseState.HorizontalScrollWheelValue) >= Settings.HorizontalScrollThreshold ? MathF.CopySign(Settings.HorizontalScrollDelta, MouseState.HorizontalScrollWheelValue) : 0f;
        #endregion Mouse
        #region Keyboard
        public bool IsPressed(Keys key) => KeyboardState.IsKeyDown(key);
        public bool WasPressed(Keys key) => PreviousKeyboardState?.IsKeyDown(key) ?? false;
        #endregion Keyboard
        #region GamePad
        public bool IsPressed(Buttons button, int player) => GamePadStates[player].IsButtonDown(button);
        public bool WasPressed(Buttons button, int player) => PreviousGamePadState?[player].IsButtonDown(button) ?? false;
        #endregion GamePad
    }
}
