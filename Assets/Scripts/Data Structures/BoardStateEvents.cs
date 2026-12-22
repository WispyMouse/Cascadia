namespace Cascadia.DataStructures
{
    /// <summary>
    /// Represents all of the "events" that can happen in a BoardState.
    /// </summary>
    public class BoardStateEvents
    {
        public delegate void OnGameStartDelegate(BoardState boardState);

        public delegate void PlayerSideTurnDelegate(BoardState boardState, PlayerSide turn);
        public delegate void PlayerMoveDelegate(BoardState newState, PlayerSide turn, MoveCommandConsequences applied);
        public delegate void PlayerSideDelegate(PlayerSide turn);
        public delegate void OnMoveUndoneDelegate(BoardState newState, MoveCommandConsequences undone);
        public delegate void ConnectionMadeDelegate(CellsConnection connection, PlayerSide side);
        public delegate void OnNoMovesRemainingDelegate();

        public OnGameStartDelegate OnGameStart;
        public PlayerSideTurnDelegate OnPlayerStartTurn;
        public PlayerMoveDelegate OnPlayerMadeMove;
        public PlayerSideDelegate OnGameConclusion;
        public OnMoveUndoneDelegate OnMoveUndone;
        /// <summary>
        /// The player was eliminated, but for some reason is back in the game.
        /// Probably because of an undo action.
        /// </summary>
        public PlayerMoveDelegate OnPlayerRestored;
        public ConnectionMadeDelegate OnConnectionMade;
        public OnNoMovesRemainingDelegate OnNoMovesRemaining;
    }
}
