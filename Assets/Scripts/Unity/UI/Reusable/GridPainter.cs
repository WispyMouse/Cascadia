namespace Cascadia.Unity.UI.Reusable
{
    using System.Collections.Generic;
    using System.Linq;
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.GameScene;
    using UnityEngine;

    /// <summary>
    /// Draws a grid on command.
    /// </summary>
    public abstract class GridPainter<TCell> : MonoBehaviour where TCell : ICellRenderer
    {
        [Header("Internal Components")]
        [SerializeReference]
        private Transform gridParent;

        protected List<TCell> InstantiatedCells { get; set; } = new List<TCell>();
        public IReadOnlyDictionary<Coordinate, TCell> PositionToCell => this.positionToCell;
        private Dictionary<Coordinate, TCell> positionToCell { get; set; } = new Dictionary<Coordinate, TCell>();

        public virtual void Paint(GameConfiguration gameConfiguration)
        {
            this.Clear();

            float xOffset = gameConfiguration.Width / 2f;
            float yOffset = gameConfiguration.Height / 2f;

            for (int xx = 0; xx < gameConfiguration.Width; xx++)
            {
                for (int yy = 0; yy < gameConfiguration.Height; yy++)
                {
                    Coordinate position = new(xx, yy);

                    // If this isn't a square map, only consider painting coordinates that are part of the map
                    if (!gameConfiguration.IsSquare && !gameConfiguration.AllCoordinates.Contains(position))
                    {
                        continue;
                    }

                    if (positionToCell.ContainsKey(position))
                    {
                        Debug.LogError($"Attempted to place unexpected extra coordinate {position}.");
                    }

                    TCell newCell = Instantiate(this.GetCellPF().SelfGameObject, this.gridParent).GetComponent<TCell>();
                    this.SetNewCellPosition(newCell, position, gameConfiguration);
                    this.InstantiatedCells.Add(newCell);
                    this.positionToCell.Add(position, newCell);
                }
            }
        }

        protected abstract void SetNewCellPosition(TCell toPosition, Coordinate coordinate, GameConfiguration forConfiguration);
        protected abstract TCell GetCellPF();

        public void Clear()
        {
            for (int ii = this.InstantiatedCells.Count - 1; ii >= 0; ii--)
            {
                Destroy(this.InstantiatedCells[ii].SelfGameObject);
            }
            this.InstantiatedCells.Clear();
            this.positionToCell.Clear();
        }
    }
}
