namespace Cascadia.Unity.UI.GameScene
{
    using System.Threading.Tasks;
    using Cascadia.DataStructures;
    using UnityEngine;
    using UnityEngine.UI;

    public class ScoreBoard : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        [Header("Internal Components")]
        [SerializeReference]
        private Transform winnerIconHolder;

        [Header("Prefabs")]
        [SerializeReference]
        private Image winnerIconImage;

        private int maxDisplayedWins { get; set; } = 9;
        private bool canUndoVictory { get; set; } = false;

        private void Awake()
        {
            for (int ii = this.winnerIconHolder.childCount - 1; ii >= 0; ii--)
            {
                Destroy(this.winnerIconHolder.GetChild(ii).gameObject);
            }

            this.boardGameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnGameConclusion += this.AddToScoreboard;
            events.OnMoveUndone += this.RemoveRecentWin;
        }

        public void AddToScoreboard(PlayerSide winner)
        {
            if (this.winnerIconHolder.childCount >= this.maxDisplayedWins)
            {
                Destroy(this.winnerIconHolder.GetChild(0).gameObject);
            }

            // Must have been a draw
            if (winner == null)
            {
                return;
            }

            this.canUndoVictory = true;

            Image newImage = Instantiate(this.winnerIconImage, this.winnerIconHolder);
            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(winner);
            profile.AssignSpriteWhenReady(newImage);
            this.canUndoVictory = true;
        }

        public void RemoveRecentWin(BoardState newState, MoveCommandConsequences undone)
        {
            if (!this.canUndoVictory)
            {
                return;
            }

            int childCount = this.winnerIconHolder.childCount;

            if (childCount == 0)
            {
                return;
            }

            this.canUndoVictory = false;

            Destroy(this.winnerIconHolder.GetChild(childCount - 1).gameObject);
        }
    }
}
