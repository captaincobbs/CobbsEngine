using XNAIUpdateable = Microsoft.Xna.Framework.IUpdateable;

namespace Engine.MonoGame.Types
{
    public interface IUpdateable : XNAIUpdateable
    {
        int XNAIUpdateable.UpdateOrder => (int)UpdatePhase;
        UpdatePhase UpdatePhase { get; }
    }
}
