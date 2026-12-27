using Engine.Core;
using Engine.MonoGame.Types;

using Microsoft.Xna.Framework;

namespace Engine.MonoGame
{
    public class EngineGame : Game
    {
        public ProgramExitReason ExitReason { get; private set; }

        public EngineGame(EngineHost host)
        {
            Diagnostics.Message("Creating game instance...");
        }
    }
}
