namespace Cascadia.Unity.UI
{
    using Cascadia.DataStructures;
    using UnityEngine;

    [CreateAssetMenu(fileName = "BoardGameListener.asset", menuName = "Cascadia/Board Game Listener")]
    public class BoardGameListener : ScriptableObject
    {
        public delegate void OnCurrentBoardStateEventsChange(BoardStateEvents events);
        public event OnCurrentBoardStateEventsChange OnCurrentEventsChanged;

        public BoardStateEvents CurrentEvents { get; private set; }

        public void SetCurrentBoardState(BoardState boardState)
        {
            this.CurrentEvents = boardState.BoardStateEvents;
            this.OnCurrentEventsChanged?.Invoke(this.CurrentEvents);
        }
    }
}
