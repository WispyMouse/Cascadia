namespace Cascadia.Unity.UI.GameScene
{
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.Reusable;
    using UnityEngine;

    public class HintController : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener gameListener;

        [Header("Scene Managers")]
        [SerializeReference]
        private GridPainter<GameCellRenderer> gridPainter;
        [SerializeReference]
        private GameConductor gameConductor;

        [Header("Public Properties")]
        private bool isOn { get; set; } = false;

        private void Awake()
        {
            this.HideHints();

            this.gameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnPlayerStartTurn += this.RefreshHints;
            events.OnGameConclusion += _ => this.HideHints();
        }

        public void ShowHints(PlayerSide side)
        {
            // TODO HACK: Find better way to reference the drawn cells
            foreach (GameCellRenderer cell in this.gameConductor.PositionsToCells.Values)
            {
                cell.SetHint(0);

                if (cell.AlreadyPlaced)
                {
                    continue;
                }

                cell.SetHint(this.gameConductor.CurrentBoardState.GenerateConsequencesFromMoveCommand(new(side, cell.Coordinate)).ConnectionsMade.Count);
            }
            this.isOn = true;
        }

        public void HideHints()
        {
            foreach (GameCellRenderer cell in this.gameConductor.PositionsToCells.Values)
            {
                cell.SetHint(0);
            }
            this.isOn = false;
        }

        public void RefreshHints(BoardState _, PlayerSide side, int __)
        {
            if (!this.isOn)
            {
                return;
            }

            this.ShowHints(side);
        }
    }
}
