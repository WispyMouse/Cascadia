namespace Cascadia.Unity.UI
{
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.GameScene;
    using UnityEngine;
    using UnityEngine.UI;

    public class WinnerBannerShower : MonoBehaviour
    {
        [Header("Scene Managers")]
        [SerializeReference]
        private GameConductor gameConductor;

        [Header("Internal Components")]
        [SerializeReference]
        private Transform holder;
        [SerializeReference]
        private Image leftWinner;
        [SerializeReference]
        private Image rightWinner;
        [SerializeReference]
        private GameObject bannerObject;

        private void Awake()
        {
            this.HideBanner();
            this.gameConductor.OnGameRestarted += this.OnBoardStateReset;
        }

        public void OnBoardStateReset(BoardState newBoardState)
        {
            this.HideBanner();
            newBoardState.BoardStateEvents.OnGameConclusion += this.OnBoardGameConclusion;
            newBoardState.BoardStateEvents.OnMoveUndone += this.OnUndo;
        }

        private void OnBoardGameConclusion(PlayerSide winner)
        {
            if (winner == null)
            {
                // There was no winner!
                return;
            }

            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(winner);
            this.ShowPlayerVictoryBanner(profile);
        }

        public void ShowPlayerVictoryBanner(PlayerProfile winner)
        {
            this.holder.gameObject.SetActive(true);
            winner.AssignSpriteWhenReady(this.leftWinner);
            winner.AssignSpriteWhenReady(this.rightWinner);
            this.bannerObject.SetActive(true);
        }

        public void HideBanner()
        {
            this.holder.gameObject.SetActive(false);
            this.bannerObject.SetActive(false);
        }

        private void OnUndo(BoardState _, MoveCommandConsequences __)
        {
            // If we can undo, then there are certainly no winners anymore. Hide the banner!
            this.HideBanner();
        }
    }
}
