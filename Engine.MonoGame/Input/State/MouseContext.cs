using Microsoft.Xna.Framework.Input;

namespace Engine.MonoGame.Input.State
{
    public class MouseContext : InputContext<MouseInput, MouseState>
    {
        public override MouseState Current { get; protected set; }
        public override MouseState Previous { get; protected set; }
        private readonly InputSettings _settings;

        public bool PositionChanged => Current.Position != Previous.Position;

        public readonly PointContext Position;
        public readonly DirectionalContext<int> VerticalScrollWheel;
        public readonly DirectionalContext<int> HorizontalScrollWheel;
        public MouseContext(ref InputSettings settings, MouseState current, MouseState previous = default)
        {
            _settings = settings;
            Current = current;
            Previous = previous;
            Position = new(Current.Position, Previous.Position);
            VerticalScrollWheel = new(current.ScrollWheelValue, previous.ScrollWheelValue);
            HorizontalScrollWheel = new(current.HorizontalScrollWheelValue, previous.HorizontalScrollWheelValue);
        }

        public override bool IsDown(MouseInput action)
        {
            return action switch
            {
                MouseInput.LeftButton => Current.LeftButton == ButtonState.Pressed,
                MouseInput.RightButton => Current.RightButton == ButtonState.Pressed,
                MouseInput.MiddleButton => Current.MiddleButton == ButtonState.Pressed,
                MouseInput.XButton1 => Current.XButton1 == ButtonState.Pressed,
                MouseInput.XButton2 => Current.XButton2 == ButtonState.Pressed,
                MouseInput.ScrollUp => Current.ScrollWheelValue >= _settings.VerticalScrollThreshold,
                MouseInput.ScrollDown => -Current.ScrollWheelValue >= _settings.VerticalScrollThreshold,
                MouseInput.ScrollLeft => -Current.HorizontalScrollWheelValue >= _settings.HorizontalScrollThreshold,
                MouseInput.ScrollRight => Current.HorizontalScrollWheelValue >= _settings.HorizontalScrollThreshold,
                _ => false
            };
        }

        public override bool IsUp(MouseInput action)
        {
            return action switch
            {
                MouseInput.LeftButton => Current.LeftButton == ButtonState.Released,
                MouseInput.RightButton => Current.RightButton == ButtonState.Released,
                MouseInput.MiddleButton => Current.MiddleButton == ButtonState.Released,
                MouseInput.XButton1 => Current.XButton1 == ButtonState.Released,
                MouseInput.XButton2 => Current.XButton2 == ButtonState.Released,
                MouseInput.ScrollUp => VerticalScrollWheel.Delta < _settings.VerticalScrollThreshold,
                MouseInput.ScrollDown => -VerticalScrollWheel.Delta < _settings.VerticalScrollThreshold,
                MouseInput.ScrollLeft => -HorizontalScrollWheel.Delta < _settings.HorizontalScrollThreshold,
                MouseInput.ScrollRight => HorizontalScrollWheel.Delta < _settings.HorizontalScrollThreshold,
                _ => false
            };
        }

        public override bool WasDown(MouseInput action)
        {
            return action switch
            {
                MouseInput.LeftButton => Previous.LeftButton == ButtonState.Pressed,
                MouseInput.RightButton => Previous.RightButton == ButtonState.Pressed,
                MouseInput.MiddleButton => Previous.MiddleButton == ButtonState.Pressed,
                MouseInput.XButton1 => Previous.XButton1 == ButtonState.Pressed,
                MouseInput.XButton2 => Previous.XButton2 == ButtonState.Pressed,
                MouseInput.ScrollUp => VerticalScrollWheel.Delta >= _settings.VerticalScrollThreshold,
                MouseInput.ScrollDown => -VerticalScrollWheel.Delta >= _settings.VerticalScrollThreshold,
                MouseInput.ScrollLeft => -HorizontalScrollWheel.Delta >= _settings.HorizontalScrollThreshold,
                MouseInput.ScrollRight => HorizontalScrollWheel.Delta >= _settings.HorizontalScrollThreshold,
                _ => false
            };
        }

        public override bool WasUp(MouseInput action)
        {
            return action switch
            {
                MouseInput.LeftButton => Previous.LeftButton == ButtonState.Released,
                MouseInput.RightButton => Previous.RightButton == ButtonState.Released,
                MouseInput.MiddleButton => Previous.MiddleButton == ButtonState.Released,
                MouseInput.XButton1 => Previous.XButton1 == ButtonState.Released,
                MouseInput.XButton2 => Previous.XButton2 == ButtonState.Released,
                MouseInput.ScrollUp => VerticalScrollWheel.Delta < _settings.VerticalScrollThreshold,
                MouseInput.ScrollDown => -VerticalScrollWheel.Delta < _settings.VerticalScrollThreshold,
                MouseInput.ScrollLeft => -HorizontalScrollWheel.Delta < _settings.HorizontalScrollThreshold,
                MouseInput.ScrollRight => HorizontalScrollWheel.Delta < _settings.HorizontalScrollThreshold,
                _ => false
            };
        }
    }
}
