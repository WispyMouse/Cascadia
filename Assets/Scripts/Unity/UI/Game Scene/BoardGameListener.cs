namespace Cascadia.Unity.UI
{
    using Cascadia.DataStructures;
    using UnityEngine;

    [CreateAssetMenu(fileName = "BoardGameListener.asset", menuName = "Cascadia/Board Game Listener")]
    public class BoardGameListener : ScriptableObject
    {
        public delegate void OnCurrentBoardStateEventsChange(BoardStateEvents events);
        public event OnCurrentBoardStateEventsChange OnCurrentEventsChanged;

        private BoardStateEvents currentEvents { get; set; }

        public void RegisterNewBoardStateEvents(BoardStateEvents events)
        {
            this.currentEvents = events;
            this.OnCurrentEventsChanged?.Invoke(this.currentEvents);
        }
    }
}
