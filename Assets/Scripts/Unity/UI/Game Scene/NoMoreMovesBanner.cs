namespace Cascadia.Unity.UI
{
    using Cascadia.DataStructures;
    using UnityEngine;
    using UnityEngine.InputSystem.LowLevel;

    public class NoMoreMovesBanner : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener listener;

        [Header("Internal Components")]
        [SerializeReference]
        private GameObject panelParent;

        private void Awake()
        {
            this.listener.OnCurrentEventsChanged += this.AssignCallbacks;
        }

        private void AssignCallbacks(BoardStateEvents events)
        {
            events.OnNoMovesRemaining += this.OnNoMoreMovesRemaining;
            events.OnMoveUndone += this.OnMoveUndone;
            events.OnGameStart += this.OnGameStarted;
        }

        private void OnNoMoreMovesRemaining()
        {
            // Explicitly being told that there are no moves left
            this.panelParent.SetActive(true);
        }

        private void OnGameStarted(BoardState boardState)
        {
            // If the game is starting, surely there are *some plays* to be made, right?
            // Let's check, just in case
            bool anyPossibleMoves = boardState.AnyLegalMovesRemainForPlayer(boardState.CurrentPlayerSide, out _);
            this.panelParent.SetActive(!anyPossibleMoves);
        }

        private void OnMoveUndone(BoardState newState, MoveCommandConsequences undone)
        {
            // If we've undone a move, surely there are moves remaining
            this.panelParent.SetActive(false);
        }
    }
}
