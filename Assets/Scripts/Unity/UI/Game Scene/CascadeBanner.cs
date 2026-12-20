namespace Cascadia.Unity.UI.GameScene
{
    using Cascadia.DataStructures;
    using Cascadia.Unity;
    using Cascadia.Unity.UI.Reusable;
    using UnityEngine;

    public class CascadeBanner : MonoBehaviour
    {
        [Header("Internal Components")]
        [SerializeReference]
        private GameObject toggleParent;
        [SerializeReference]
        private CascadeText cascadeAnimator;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        private void Awake()
        {
            this.boardGameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
            this.toggleParent.SetActive(false);
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnPlayerStartTurn += this.OnMoveMade;
            events.OnMoveUndone += this.OnMoveUndone;
            events.OnGameConclusion += this.OnGameConclusion;
        }

        public void OnMoveUndone(BoardState newState, MoveCommandConsequences undone) => this.OnMoveMade(newState, undone.FromCommand.Side);

        public void OnMoveMade(BoardState newState, PlayerSide side)
        {
            if (newState.CurrentCascadeLevel == 0)
            {
                this.toggleParent.SetActive(false);
                return;
            }

            this.toggleParent.SetActive(true);
            if (newState.CurrentCascadeLevel == 1)
            {
                this.cascadeAnimator.TextString = "Row x1";
            }
            else
            {
                this.cascadeAnimator.TextString = $"Cascade x{newState.CurrentCascadeLevel}";
            }

            this.cascadeAnimator.EnableAnimation(1f / newState.CurrentCascadeLevel);
        }

        public void OnGameConclusion(PlayerSide winner)
        {
            this.toggleParent.SetActive(false);
        }
    }
}
