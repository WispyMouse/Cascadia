namespace Cascadia.Unity.UI
{
    using System.Collections.Generic;
    using System.Linq;
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.GameScene;
    using UnityEngine;

    public class LineRendererManager : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeReference]
        private GameplayGridPainter gridPainter;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        [Header("Prefabs")]
        [SerializeReference]
        private LineRenderer lineRendererPF;

        private List<LineRenderer> solutionLineRenderers { get; set; } = new List<LineRenderer>();
        private Dictionary<CellsConnection, LineRenderer> connectionToRenderer { get; set; } = new Dictionary<CellsConnection, LineRenderer>();

        private void Awake()
        {
            this.boardGameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        public void RegisterCallbacks(BoardStateEvents newEvents)
        {
            for (int ii = this.solutionLineRenderers.Count - 1; ii >= 0; ii--)
            {
                Destroy(this.solutionLineRenderers[ii].gameObject);
            }

            this.solutionLineRenderers.Clear();
            this.connectionToRenderer.Clear();

            newEvents.OnConnectionMade += this.DrawLineBetween;
            newEvents.OnMoveUndone += this.OnUndo;
        }

        public void DrawLineBetween(CellsConnection connection, PlayerSide side)
        {
            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(side);

            LineRenderer newRenderer = Instantiate(this.lineRendererPF);
            newRenderer.SetPosition(0, this.gridPainter.PositionToCell[connection.Root].transform.position + (Vector3.back * 5f));
            newRenderer.SetPosition(1, this.gridPainter.PositionToCell[connection.Tail].transform.position + (Vector3.back * 5f));
            newRenderer.startColor = profile.KnockoutColor;
            newRenderer.endColor = profile.KnockoutColor;
            this.solutionLineRenderers.Add(newRenderer);
            this.connectionToRenderer.Add(connection, newRenderer);
        }

        public void OnUndo(BoardState newState, MoveCommandConsequences undone)
        {
            foreach (CellsConnection connectionToRemove in undone.ConnectionsMade)
            {
                LineRenderer renderer = this.connectionToRenderer[connectionToRemove];
                this.connectionToRenderer.Remove(connectionToRemove);
                this.solutionLineRenderers.Remove(renderer);
                Destroy(renderer.gameObject);
            }
        }
    }
}
