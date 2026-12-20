namespace Cascadia.DataStructures
{
    /// <summary>
    /// Represents all of the "events" that can happen in a BoardState.
    /// </summary>
    public class BoardStateEvents
    {
        public delegate void OnGameStartDelegate(BoardState boardState);
        public OnGameStartDelegate OnGameStart;

        public delegate void PlayerSideTurnDelegate(BoardState boardState, PlayerSide turn);
        public PlayerSideTurnDelegate OnPlayerStartTurn;
        public delegate void PlayerSideDelegate(PlayerSide turn);
        public PlayerSideDelegate OnPlayerMadeMove;

        /// <summary>
        /// The player was eliminated, but for some reason is back in the game.
        /// Probably because of an undo action.
        /// </summary>
        public PlayerSideDelegate OnPlayerRestored;

        public delegate void OnMoveUndoneDelegate(BoardState newState, MoveCommandConsequences undone);
        public OnMoveUndoneDelegate OnMoveUndone;

        public delegate void OnGameConclusionDelegate(PlayerSide winner);
        public OnGameConclusionDelegate OnGameConclusion;
    }
}
