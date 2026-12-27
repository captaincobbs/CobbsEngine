using System.Collections.Generic;

using Microsoft.Xna.Framework;

namespace Engine.MonoGame.Types.Shape
{
    public interface IShape
    {
        Vector2 Position { get; }
        /// <summary>Points are in perimeter order</summary>
        IReadOnlyList<Vector2> Points { get; }
        bool Contains(Vector2 point);
        Rectangle Bounds { get; }
    }
}
