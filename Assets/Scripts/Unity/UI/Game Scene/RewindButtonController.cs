namespace Cascadia.Unity.UI
{
    using System.Linq;
    using Cascadia.DataStructures;
    using UnityEngine;

    public class RewindButtonController : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener listener;

        [Header("Internal Components")]
        [SerializeReference]
        private GameObject rewindButtonToggleOn;
        [SerializeReference]
        private GameObject rewindButtonToggleOff;

        private void Awake()
        {
            this.rewindButtonToggleOn.SetActive(false);
            this.rewindButtonToggleOff.SetActive(false);
            this.listener.OnCurrentEventsChanged += this.RegisterEvents;
        }

        private void RegisterEvents(BoardStateEvents events)
        {
            events.OnMoveUndone += this.OnMoveUndone;
            events.OnPlayerMadeMove += this.OnPlayerMadeMove;
            events.OnGameStart += this.OnGameStart;
        }

        public void OnMoveUndone(BoardState newState, MoveCommandConsequences undone)
        {
            // The rewind button toggle should be ON if there are any moves left to undo,
            // otherwise OFF
            bool moveRemaining = newState.MoveCommandsApplied.Any();
            this.rewindButtonToggleOn.SetActive(moveRemaining);
            this.rewindButtonToggleOff.SetActive(!moveRemaining);
        }

        public void OnPlayerMadeMove(BoardState newState, PlayerSide turn, MoveCommandConsequences applied)
        {
            // A move was made; we're definitely supposed to show the rewind button now
            this.rewindButtonToggleOn.SetActive(true);
            this.rewindButtonToggleOff.SetActive(false);
        }

        public void OnGameStart(BoardState boardState)
        {
            // This is the start of the game. There's definitely nothing to undo.
            this.rewindButtonToggleOn.SetActive(false);
            this.rewindButtonToggleOff.SetActive(true);
        }
    }
}
