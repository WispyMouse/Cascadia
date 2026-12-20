namespace Cascadia.Unity.UI.GameScene
{
    using System.Collections.Generic;
    using Cascadia.DataStructures;
    using UnityEngine;

    public class WinnerAnimation : MonoBehaviour
    {
        public PlayerProfile ToDisplay;

        [Header("Scene Managers")]
        [SerializeReference]
        private GameConductor gameConductor;

        [Header("Internal Components")]
        [SerializeReference]
        private GameObject animationParent;

        [Header("Private Fields")]
        [SerializeField]
        private float distanceOut = 100f;
        [SerializeField]
        private int amount = 0;

        [Header("Prefabs")]
        [SerializeReference]
        private WinnerAnimationItem winnerAnimationItemPF;

        [Header("Private Properties")]
        private List<WinnerAnimationItem> winnerAnimations { get; set; } = new();

        private void Awake()
        {
            this.animationParent.SetActive(false);
            this.gameConductor.OnGameRestarted += this.OnBoardStateReset;
        }

        public void OnBoardStateReset(BoardState newBoardState)
        {
            this.animationParent.SetActive(false);
            newBoardState.BoardStateEvents.OnGameConclusion += this.DeclareWinner;
            newBoardState.BoardStateEvents.OnMoveUndone += this.ClearWinner;
        }

        public void DeclareWinner(PlayerSide side)
        {
            // No one is a winner!
            if (side == null)
            {
                return;
            }

            this.animationParent.SetActive(true);

            this.ToDisplay = PersistentGameConfiguration.Singleton.GetPlayerProfile(side);

            if (this.ToDisplay == null)
            {
                Debug.LogError($"Set {nameof(this.ToDisplay)} before making enabled in order to display animation.", this);
                return;
            }

            for (int ii = 0; ii < this.amount; ii++)
            {
                WinnerAnimationItem current;

                if (this.winnerAnimations.Count > ii)
                {
                    current = this.winnerAnimations[ii];
                }
                else
                {
                    current = Instantiate(this.winnerAnimationItemPF, this.animationParent.transform);
                    this.winnerAnimations.Add(current);
                }

                current.GetComponent<RectTransform>().anchoredPosition = Random.insideUnitCircle * this.distanceOut;
                this.ToDisplay.AssignSpriteWhenReady(current.Image);
            }
        }

        public void ClearWinner(BoardState newState, MoveCommandConsequences _)
        {
            this.animationParent.SetActive(false);
        }
    }
}
