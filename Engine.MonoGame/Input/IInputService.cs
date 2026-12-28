using System.Collections.Generic;

using Engine.Core.Services;

namespace Engine.MonoGame.Input
{
    public interface IInputService : IService
    {
        HashSet<int> Players { get; }

        #region Players
        bool AddPlayer(int index);
        bool AddPlayers(HashSet<int> indices);
        bool RemovePlayer(int index);
        bool RemovePlayers(HashSet<int> indices);
        #endregion Players

        #region Keyboard

        #endregion Keyboard

        #region Mouse

        #endregion Mouse

        #region GamePad

        #endregion GamePad
    }
}
