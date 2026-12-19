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
            newState.OnPlayerStartTurn += this.UpdateToNewTurn;
            newState.OnGameStart += this.ResetGame;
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

        public void UpdateToNewTurn(BoardState boardState, PlayerSide newTurn, int _)
        {
            for (int ii = 0; ii < boardState.BasedOnConfiguration.PlayerCount; ii++)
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

        public void RestorePlayer(PlayerSide side) => this.entries[side.TurnOrderIndex].RestorePlayer(side);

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
    }
}
