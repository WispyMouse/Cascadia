namespace Cascadia.Unity.UI.GameScene
{
    using System.Collections.Generic;
    using Cascadia.DataStructures;
    using UnityEngine;

    public class CurrentTurnPanel : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeReference]
        private HintController hintController;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        [Header("Internal Components")]
        [SerializeReference]
        private Transform currentTurnPanelEntryParent;

        [Header("Prefabs")]
        [SerializeReference]
        private CurrentTurnPanelEntry currentTurnPanelEntryPF;

        public IReadOnlyList<CurrentTurnPanelEntry> Entries => this.entries;
        private List<CurrentTurnPanelEntry> entries { get; set; } = new List<CurrentTurnPanelEntry>();

        private void Awake()
        {
            this.boardGameListener.OnCurrentEventsChanged += this.RegisterEventCallbacks;
        }

        private void RegisterEventCallbacks(BoardStateEvents newState)
        {
            newState.OnPlayerMadeMove += this.UpdateCascadeFromMove;
            newState.OnPlayerMadeMove += this.KnockOutFromMove;
            newState.OnPlayerStartTurn += this.UpdateToNewTurn;
            newState.OnGameStart += this.ResetGame;
            newState.OnPlayerRestored += this.ConsiderRestore;
            newState.OnGameConclusion += this.SelectWinningPlayer;

        }

        public void ResetGame(BoardState boardState)
        {
            for (int ii = this.currentTurnPanelEntryParent.childCount - 1; ii >= 0; ii--)
            {
                GameObject currentGO = this.currentTurnPanelEntryParent.GetChild(ii).gameObject;
                currentGO.SetActive(false);
                Destroy(currentGO);
            }

            this.entries.Clear();

            for (int playerIndex = 0, count = boardState.PlayerCount; playerIndex < count; playerIndex++)
            {
                CurrentTurnPanelEntry newTurn = Instantiate(this.currentTurnPanelEntryPF, this.currentTurnPanelEntryParent);
                this.entries.Add(newTurn);

                PlayerSide side = boardState.PlayerOrder[playerIndex];
                newTurn.RepresentProfile(PersistentGameConfiguration.Singleton.GetPlayerProfile(side), side);

                newTurn.OnShowHints += this.SetHints;
                newTurn.OnHideHints += this.HideHints;
            }

            this.HideHints();
        }

        public void UpdateToNewTurn(BoardState boardState, PlayerSide newTurn)
        {
            for (int ii = 0; ii < this.entries.Count; ii++)
            {
                this.entries[ii].SetCurrentTurn(ii == newTurn.TurnOrderIndex);
            }

            this.HideHints();
        }

        public void KnockOutPlayer(PlayerSide playerSide)
        {
            // We're assuming that entries are arranged in turn order index, so we can knockout
            // whatever entry is mapped to that turn order
            this.entries[playerSide.TurnOrderIndex].MarkKnockout();
        }

        public void UpdateCascadeFromMove(BoardState newState, PlayerSide played, MoveCommandConsequences move)
        {
            this.SetCascade(played, move.ConnectionsMade.Count);
        }

        public void KnockOutFromMove(BoardState _, PlayerSide __, MoveCommandConsequences consequences)
        {
            foreach (PlayerSide playerSideRemoved in consequences.PlayerSidesRemoved)
            {
                Debug.Log($"[{nameof(CurrentTurnPanel)}] [{nameof(KnockOutFromMove)}] Player removed by this play: TURN ORDER {playerSideRemoved.TurnOrderIndex}");
                this.KnockOutPlayer(playerSideRemoved);
            }
        }

        public void ConsiderRestore(BoardState newState, PlayerSide sideToRestore, MoveCommandConsequences undoneCommand)
        {
            foreach (PlayerSide curPlayer in undoneCommand.PlayerSidesRemoved)
            {
                this.entries[curPlayer.TurnOrderIndex].RestorePlayer(sideToRestore);
            }
        }

        public void SetCascade(PlayerSide playerSide, int cascadeLevel) => this.entries[playerSide.TurnOrderIndex].SetCascade(cascadeLevel);

        public void SetHints(PlayerSide side)
        {
            for (int ii = 0, count = this.entries.Count; ii < count; ii++)
            {
                this.SetHint(side, ii == side.TurnOrderIndex);
            }
        }

        public void SetHint(PlayerSide playerSide, bool shown)
        {
            if (!shown)
            {
                return;
            }

            this.hintController.ShowHints(playerSide);
        }

        public void HideHints() => this.hintController.HideHints();

        public void SelectWinningPlayer(PlayerSide winner)
        {
            foreach (CurrentTurnPanelEntry entry in this.entries)
            {
                if (entry.RepresentedSide == winner)
                {
                    entry.HighlightWinner();
                }
                else
                {
                    entry.MarkKnockout();
                }
            }
        }
    }
}
