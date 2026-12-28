using Microsoft.Xna.Framework;

namespace Engine.MonoGame.Input
{
    public readonly struct DirectionalContext<T> where T : System.Numerics.INumber<T>
    {
        public readonly T Value;
        public readonly T Delta;
        public DirectionalContext(T current, T previous)
        {
            Value = current;
            Delta = previous - current;
        }
    }

    public readonly struct VectorContext
    {
        public readonly Vector2 Value;
        public readonly Vector2 Delta;

        public VectorContext(Vector2 current, Vector2 previous)
        {
            Value = current;
            Delta = previous - current;
        }
    }

    public readonly struct PointContext
    {
        public readonly Point Value;
        public readonly Point Delta;

        public PointContext(Point current, Point previous)
        {
            Value = current;
            Delta = previous - current;
        }
    }
}
