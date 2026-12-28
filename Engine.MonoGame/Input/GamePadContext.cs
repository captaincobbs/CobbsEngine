using Engine.MonoGame.Input.State;

using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input
{
    public class GamePadContext : InputContext<GamePadInput, GamePadState>
    {
        public override GamePadState Current { get; protected set; }
        public override GamePadState Previous { get; protected set; }
        private readonly InputSettings _settings;

        public VectorContext LeftStick => new(Current.ThumbSticks.Left, Previous.ThumbSticks.Left);
        public VectorContext RightStick => new(Current.ThumbSticks.Right, Previous.ThumbSticks.Right);
        public DirectionalContext<float> LeftTrigger => new(Current.Triggers.Left, Previous.Triggers.Left);
        public DirectionalContext<float> RightTrigger => new(Current.Triggers.Right, Previous.Triggers.Right);
        public bool IsConnected => Current.IsConnected;

        public GamePadContext(ref InputSettings settings, GamePadState current, GamePadState previous = default)
        {
            _settings = settings;
            Current = current;
            Previous = previous;
        }

        public override bool IsDown(GamePadInput button)
        {
            return button switch
            {
                GamePadInput.A => Current.Buttons.A == ButtonState.Pressed,
                GamePadInput.B => Current.Buttons.B == ButtonState.Pressed,
                GamePadInput.X => Current.Buttons.X == ButtonState.Pressed,
                GamePadInput.Y => Current.Buttons.Y == ButtonState.Pressed,

                GamePadInput.Start => Current.Buttons.Start == ButtonState.Pressed,
                GamePadInput.Back => Current.Buttons.Back == ButtonState.Pressed,
                GamePadInput.BigButton => Current.Buttons.BigButton == ButtonState.Pressed,

                GamePadInput.DPadUp => Current.DPad.Up == ButtonState.Pressed,
                GamePadInput.DPadDown => Current.DPad.Down == ButtonState.Pressed,
                GamePadInput.DPadLeft => Current.DPad.Left == ButtonState.Pressed,
                GamePadInput.DPadRight => Current.DPad.Right == ButtonState.Pressed,

                GamePadInput.LeftShoulder => Current.Buttons.LeftShoulder == ButtonState.Pressed,
                GamePadInput.RightShoulder => Current.Buttons.RightShoulder == ButtonState.Pressed,

                GamePadInput.LeftTrigger => Current.Triggers.Left >= _settings.TriggerTreshold,
                GamePadInput.RightTrigger => Current.Triggers.Right >= _settings.TriggerTreshold,

                GamePadInput.LeftStick => Current.Buttons.LeftStick == ButtonState.Pressed,
                GamePadInput.LeftStickUp => Current.ThumbSticks.Left.Y >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickDown => -Current.ThumbSticks.Left.Y >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickLeft => -Current.ThumbSticks.Left.X >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickRight => Current.ThumbSticks.Left.X >= _settings.ThumbstickThreshold,

                GamePadInput.RightStick => Current.Buttons.RightStick == ButtonState.Pressed,
                GamePadInput.RightStickUp => Current.ThumbSticks.Right.Y >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickDown => -Current.ThumbSticks.Right.Y >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickLeft => -Current.ThumbSticks.Right.X >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickRight => Current.ThumbSticks.Right.X >= _settings.ThumbstickThreshold,

                _ => false
            };
        }

        public override bool IsUp(GamePadInput button)
        {
            return button switch
            {
                GamePadInput.A => Current.Buttons.A == ButtonState.Released,
                GamePadInput.B => Current.Buttons.B == ButtonState.Released,
                GamePadInput.X => Current.Buttons.X == ButtonState.Released,
                GamePadInput.Y => Current.Buttons.Y == ButtonState.Released,

                GamePadInput.Start => Current.Buttons.Start == ButtonState.Released,
                GamePadInput.Back => Current.Buttons.Back == ButtonState.Released,
                GamePadInput.BigButton => Current.Buttons.BigButton == ButtonState.Released,

                GamePadInput.DPadUp => Current.DPad.Up == ButtonState.Released,
                GamePadInput.DPadDown => Current.DPad.Down == ButtonState.Released,
                GamePadInput.DPadLeft => Current.DPad.Left == ButtonState.Released,
                GamePadInput.DPadRight => Current.DPad.Right == ButtonState.Released,

                GamePadInput.LeftShoulder => Current.Buttons.LeftShoulder == ButtonState.Released,
                GamePadInput.RightShoulder => Current.Buttons.RightShoulder == ButtonState.Released,

                GamePadInput.LeftTrigger => Current.Triggers.Left < _settings.TriggerTreshold,
                GamePadInput.RightTrigger => Current.Triggers.Right < _settings.TriggerTreshold,

                GamePadInput.LeftStick => Current.Buttons.LeftStick == ButtonState.Released,
                GamePadInput.LeftStickUp => Current.ThumbSticks.Left.Y < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickDown => -Current.ThumbSticks.Left.Y < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickLeft => -Current.ThumbSticks.Left.X < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickRight => -Current.ThumbSticks.Left.X < _settings.ThumbstickThreshold,

                GamePadInput.RightStick => Current.Buttons.RightStick == ButtonState.Released,
                GamePadInput.RightStickUp => Current.ThumbSticks.Right.Y < _settings.ThumbstickThreshold,
                GamePadInput.RightStickDown => -Current.ThumbSticks.Right.Y < _settings.ThumbstickThreshold,
                GamePadInput.RightStickLeft => -Current.ThumbSticks.Right.X < _settings.ThumbstickThreshold,
                GamePadInput.RightStickRight => Current.ThumbSticks.Right.X < _settings.ThumbstickThreshold,

                _ => false
            };
        }

        public override bool WasDown(GamePadInput button)
        {
            return button switch
            {
                GamePadInput.A => Previous.Buttons.A == ButtonState.Pressed,
                GamePadInput.B => Previous.Buttons.B == ButtonState.Pressed,
                GamePadInput.X => Previous.Buttons.X == ButtonState.Pressed,
                GamePadInput.Y => Previous.Buttons.Y == ButtonState.Pressed,

                GamePadInput.Start => Previous.Buttons.Start == ButtonState.Pressed,
                GamePadInput.Back => Previous.Buttons.Back == ButtonState.Pressed,
                GamePadInput.BigButton => Previous.Buttons.BigButton == ButtonState.Pressed,

                GamePadInput.DPadUp => Previous.DPad.Up == ButtonState.Pressed,
                GamePadInput.DPadDown => Previous.DPad.Down == ButtonState.Pressed,
                GamePadInput.DPadLeft => Previous.DPad.Left == ButtonState.Pressed,
                GamePadInput.DPadRight => Previous.DPad.Right == ButtonState.Pressed,

                GamePadInput.LeftShoulder => Previous.Buttons.LeftShoulder == ButtonState.Pressed,
                GamePadInput.RightShoulder => Previous.Buttons.RightShoulder == ButtonState.Pressed,

                GamePadInput.LeftTrigger => Previous.Triggers.Left >= _settings.TriggerTreshold,
                GamePadInput.RightTrigger => Previous.Triggers.Right >= _settings.TriggerTreshold,

                GamePadInput.LeftStick => Previous.Buttons.LeftStick == ButtonState.Pressed,
                GamePadInput.LeftStickUp => Previous.ThumbSticks.Left.Y >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickDown => -Previous.ThumbSticks.Left.Y >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickLeft => -Previous.ThumbSticks.Left.X >= _settings.ThumbstickThreshold,
                GamePadInput.LeftStickRight => Previous.ThumbSticks.Left.X >= _settings.ThumbstickThreshold,

                GamePadInput.RightStick => Previous.Buttons.RightStick == ButtonState.Pressed,
                GamePadInput.RightStickUp => Previous.ThumbSticks.Right.Y >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickDown => -Previous.ThumbSticks.Right.Y >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickLeft => -Previous.ThumbSticks.Right.X >= _settings.ThumbstickThreshold,
                GamePadInput.RightStickRight => Previous.ThumbSticks.Right.X >= _settings.ThumbstickThreshold,

                _ => false
            };
        }

        public override bool WasUp(GamePadInput button)
        {
            return button switch
            {
                GamePadInput.A => Previous.Buttons.A == ButtonState.Released,
                GamePadInput.B => Previous.Buttons.B == ButtonState.Released,
                GamePadInput.X => Previous.Buttons.X == ButtonState.Released,
                GamePadInput.Y => Previous.Buttons.Y == ButtonState.Released,

                GamePadInput.Start => Previous.Buttons.Start == ButtonState.Released,
                GamePadInput.Back => Previous.Buttons.Back == ButtonState.Released,
                GamePadInput.BigButton => Previous.Buttons.BigButton == ButtonState.Released,

                GamePadInput.DPadUp => Previous.DPad.Up == ButtonState.Released,
                GamePadInput.DPadDown => Previous.DPad.Down == ButtonState.Released,
                GamePadInput.DPadLeft => Previous.DPad.Left == ButtonState.Released,
                GamePadInput.DPadRight => Previous.DPad.Right == ButtonState.Released,

                GamePadInput.LeftShoulder => Previous.Buttons.LeftShoulder == ButtonState.Released,
                GamePadInput.RightShoulder => Previous.Buttons.RightShoulder == ButtonState.Released,

                GamePadInput.LeftTrigger => Previous.Triggers.Left < _settings.TriggerTreshold,
                GamePadInput.RightTrigger => Previous.Triggers.Right < _settings.TriggerTreshold,

                GamePadInput.LeftStick => Previous.Buttons.LeftStick == ButtonState.Released,
                GamePadInput.LeftStickUp => Previous.ThumbSticks.Left.Y < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickDown => -Previous.ThumbSticks.Left.Y < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickLeft => -Previous.ThumbSticks.Left.X < _settings.ThumbstickThreshold,
                GamePadInput.LeftStickRight => Previous.ThumbSticks.Left.X < _settings.ThumbstickThreshold,

                GamePadInput.RightStick => Previous.Buttons.RightStick == ButtonState.Released,
                GamePadInput.RightStickUp => Previous.ThumbSticks.Right.Y < _settings.ThumbstickThreshold,
                GamePadInput.RightStickDown => -Previous.ThumbSticks.Right.Y < _settings.ThumbstickThreshold,
                GamePadInput.RightStickLeft => -Previous.ThumbSticks.Right.X < _settings.ThumbstickThreshold,
                GamePadInput.RightStickRight => Previous.ThumbSticks.Right.X < _settings.ThumbstickThreshold,

                _ => false
            };
        }

        public float GetRaw(GamePadInput action)
        {
            return action switch
            {
                // Buttons
                GamePadInput.A => Current.IsButtonDown(Buttons.A) ? 1f : 0f,
                GamePadInput.B => Current.IsButtonDown(Buttons.B) ? 1f : 0f,
                GamePadInput.X => Current.IsButtonDown(Buttons.X) ? 1f : 0f,
                GamePadInput.Y => Current.IsButtonDown(Buttons.Y) ? 1f : 0f,

                GamePadInput.Start => Current.IsButtonDown(Buttons.Start) ? 1f : 0f,
                GamePadInput.Back => Current.IsButtonDown(Buttons.Back) ? 1f : 0f,
                GamePadInput.BigButton => Current.IsButtonDown(Buttons.BigButton) ? 1f : 0f,

                GamePadInput.DPadUp => Current.DPad.Up == ButtonState.Pressed ? 1f : 0f,
                GamePadInput.DPadDown => Current.DPad.Down == ButtonState.Pressed ? 1f : 0f,
                GamePadInput.DPadLeft => Current.DPad.Left == ButtonState.Pressed ? 1f : 0f,
                GamePadInput.DPadRight => Current.DPad.Right == ButtonState.Pressed ? 1f : 0f,

                GamePadInput.LeftStick => Current.Buttons.LeftStick == ButtonState.Pressed ? 1f : 0f,
                GamePadInput.RightStick => Current.Buttons.RightStick == ButtonState.Pressed ? 1f : 0f,
                // Triggers
                GamePadInput.LeftTrigger => Current.Triggers.Left,
                GamePadInput.RightTrigger => Current.Triggers.Right,
                // Left Stick
                GamePadInput.LeftStickUp => Current.ThumbSticks.Left.Y,
                GamePadInput.LeftStickDown => Current.ThumbSticks.Left.Y,
                GamePadInput.LeftStickLeft => Current.ThumbSticks.Left.X,
                GamePadInput.LeftStickRight => Current.ThumbSticks.Left.X,
                // Right Stick
                GamePadInput.RightStickUp => Current.ThumbSticks.Right.Y,
                GamePadInput.RightStickDown => Current.ThumbSticks.Right.Y,
                GamePadInput.RightStickLeft => Current.ThumbSticks.Right.X,
                GamePadInput.RightStickRight => Current.ThumbSticks.Right.X,
                _ => 0f
            };
        }
    }
}
