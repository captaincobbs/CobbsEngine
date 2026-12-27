using System;

using XNAIDrawable = Microsoft.Xna.Framework.IDrawable;

namespace Engine.MonoGame.Types
{
    public interface IDrawable : XNAIDrawable
    {
        event EventHandler<EventArgs> DrawLayersChanged;
        DrawLayers DrawLayer { get; }
    }
}
