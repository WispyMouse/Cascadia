namespace Cascadia.Unity.UI.GameScene
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.Audio;
    using Cascadia.Unity.UI.Reusable;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem;
    using UnityEngine.SceneManagement;
    using UnityEngine.UI;

    public class GameConductor : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeReference]
        private Camera clickCamera;
        [SerializeReference]
        private GameplayGridPainter gridPainter;
        [SerializeReference]
        private GameObject noMoreMovesPanel;
        [SerializeReference]
        private GameObject rewindButtonHolder;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        public bool GameConductorWarmedUp { get; private set; } = false;

        public IReadOnlyDictionary<Coordinate, GameCellRenderer> PositionsToCells { get; set; } = new Dictionary<Coordinate, GameCellRenderer>();

        public BoardState CurrentBoardState { get; set; }

        private bool canAwardChallengeWin { get; set; } = true;

        public async Awaitable Start()
        {
            while (!PersistentGameConfiguration.Singleton.ConfigurationLoaded)
            {
                await Awaitable.NextFrameAsync();
            }

            // Wait until everyone's sprites are set up
            if (PersistentGameConfiguration.Singleton.Players.Any(x => x.SpriteStatus != PlayerProfile.PlayerProfileSpriteStatus.Saturated))
            {
                Debug.Log($"Waiting for players that don't have an assigned sprite yet");
                do
                {
                    await Awaitable.NextFrameAsync();
                } while (PersistentGameConfiguration.Singleton.Players.Any(x => x.SpriteStatus != PlayerProfile.PlayerProfileSpriteStatus.Saturated));
            }

            this.ResetGame();
        }

        public void ResetGame()
        {
            this.rewindButtonHolder.SetActive(false);
            this.noMoreMovesPanel.SetActive(false);

            this.CurrentBoardState = new BoardState(PersistentGameConfiguration.Singleton.GameConfiguration);

            foreach (PlayerProfile curProfile in PersistentGameConfiguration.Singleton.Players)
            {
                this.CurrentBoardState.GetPlayerSideForProfileIndex(curProfile.Index).IsAI = curProfile.IsAI;
            }

            this.CurrentBoardState.BoardStateEvents.OnGameConclusion += async player => { await this.DeclarePlayerVictorious(player); };

            this.gridPainter.Paint(PersistentGameConfiguration.Singleton.GameConfiguration);
            this.PositionsToCells = this.gridPainter.PositionToCells;

            this.canAwardChallengeWin = true;
            this.GameConductorWarmedUp = true;

            this.boardGameListener.RegisterNewBoardStateEvents(this.CurrentBoardState.BoardStateEvents);
            this.CurrentBoardState.DeclareStartOfGame();
        }

        public void ChooseCell(Coordinate toChoose) => this.ChooseCell(this.PositionsToCells[toChoose]);

        public void ChooseCell(GameCellRenderer toChoose)
        {
            Debug.Log($"[{nameof(GameConductor)}] [{nameof(ChooseCell)}] Attempting to choose cell {toChoose.Coordinate}", this);

            PlayerSide takingTurn = this.CurrentBoardState.CurrentPlayerSide;
            PlayerProfile player = PersistentGameConfiguration.Singleton.GetPlayerProfile(takingTurn);
            MoveCommand command = new(takingTurn, toChoose.Coordinate);

            if (!this.CurrentBoardState.MoveCommandLegalToPlay(command))
            {
                // TODO: Indicate why you can't place something in this state
                Debug.LogError("[{nameof(GameConductor)}] [{nameof(ChooseCell)}] Can't play that command! We should tell the user why somehow.", this);
                return;
            }

            foreach (GameCellRenderer curCell in this.PositionsToCells.Values)
            {
                curCell.SetHighlightStatus(false);
            }

            RandomBlipPlayer.Singleton.PlayRandomSound();

            MoveCommandConsequences consequences = this.CurrentBoardState.GenerateConsequencesFromMoveCommand(command);

            toChoose.SetSide(player, GameCellRenderer.ShowOwnershipStateEnum.Owned);

            foreach (CellsConnection solution in consequences.ConnectionsMade)
            {
                foreach (Coordinate curCell in solution.Cells)
                {
                    this.PositionsToCells[curCell].SetHighlightStatus(true);
                }
            }

            this.CurrentBoardState.ApplyMoveCommand(command);
            this.rewindButtonHolder.SetActive(true);

            toChoose.SetHighlightStatus(true);
        }

        public async Awaitable DeclarePlayerVictorious(PlayerSide winner)
        {
            if (winner == null)
            {
                // If there are no more moves possible, the game is over! Tough luck, everyone.
                this.noMoreMovesPanel.SetActive(true);
                return;
            }

            PlayerProfile player = PersistentGameConfiguration.Singleton.GetPlayerProfile(winner);

            // If the player won a "challenge", we should save that progress and visualize it
            if (this.canAwardChallengeWin && PersistentGameConfiguration.Singleton.ChallengeIsSet
                && winner != null && winner.PlayerProfileIndex == 0)
            {
                this.canAwardChallengeWin = false;
                await SaveGameManager.Singleton.SaveChallengeWin(PersistentGameConfiguration.Singleton.CurrentChallenge);
            }
        }

        public void MainMenu() => SceneManager.LoadScene(0);

        /// <summary>
        /// You can't have [int] return type for OnClick functions, so this
        /// simply wraps up <see cref="Rewind"/> in a callable.
        /// </summary>
        public void RewindButton()
        {
            this.Rewind(forceRewindToPlayer: true);
        }

        public int Rewind(bool forceRewindToPlayer = false)
        {
            int turnsRewound = 0;

            // With forceRewindToPlayer, rewind until we reach the last human move, or the beginning of the game.
            // With the flag off, rewind one move at a time, even if the destination would be an AI
            while (this.CurrentBoardState.MoveCommandsApplied.Count > 0)
            {
                MoveCommandConsequences undoneCommand = this.CurrentBoardState.ReversePreviousMoveCommand();
                turnsRewound++;

                this.PositionsToCells[undoneCommand.FromCommand.Position].Clear();

                // When we reach a non-ai human player, stop
                // This way we'll "undo" AI turns until we paint over them.
                // If we don't, our undo might get re-done by the AI
                if (!forceRewindToPlayer || !PersistentGameConfiguration.Singleton.GetPlayerProfile(this.CurrentBoardState.CurrentPlayerSide).IsAI)
                {
                    break;
                }
            }

            // Can't have a winner anymore; the game is no longer over, if it was
            this.noMoreMovesPanel.SetActive(false);

            foreach (ICellRenderer curCell in this.PositionsToCells.Values)
            {
                curCell.SetHighlightStatus(false);
            }

            // If there is a previous move, then highlight spaces
            // as though this was the most recently made move
            MoveCommandConsequences? latestCommand = this.CurrentBoardState.LastPlay;
            if (latestCommand.HasValue)
            {
                this.PositionsToCells[latestCommand.Value.FromCommand.Position].SetHighlightStatus(true);

                foreach (Coordinate curCoordinate in latestCommand.Value.ConnectionsMade.SelectMany(x => x.Cells))
                {
                    this.PositionsToCells[curCoordinate].SetHighlightStatus(true);
                }
            }

            // Remind it that it's now someone's turn, who might have been eliminated before
            return turnsRewound;
        }
    }
}
