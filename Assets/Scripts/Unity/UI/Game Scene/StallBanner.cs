namespace Cascadia.Unity.UI.GameScene
{
    using Cascadia.DataStructures;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class StallBanner : MonoBehaviour
    {
        [Header("Internal Components")]
        [SerializeReference]
        private GameObject stallBannerGO;
        [SerializeReference]
        private Image colorable;
        [SerializeReference]
        private TMP_Text stallBannerText;

        [Header("Private Properties")]
        private float curTimeForAttentionState { get; set; } = 0;

        [Header("Private Fields")]
        [SerializeField]
        private Color neutralColor;
        [SerializeField]
        private Color attentionColor;
        [SerializeField]
        private float timeForAttentionState = 3f;
        [SerializeField]
        private AnimationCurve attentionStateLerpColorTimer;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        private void Awake()
        {
            this.colorable.color = this.neutralColor;
            this.Clear(null);

            this.boardGameListener.OnCurrentEventsChanged += this.RegisterEventCallbacks;
        }

        private void RegisterEventCallbacks(BoardStateEvents listener)
        {
            listener.OnPlayerStartTurn += this.OnTurnUpdate;
            listener.OnGameConclusion += this.Clear;
        }

        public void OnTurnUpdate(BoardState currentBoardState, PlayerSide _, int roundNumber)
        {
            this.colorable.color = this.neutralColor;

            if (currentBoardState.StallTurnEmbargoLifted())
            {
                this.stallBannerGO.SetActive(false);
                return;
            }

            this.stallBannerGO.SetActive(true);

            int remainingTurns = currentBoardState.BasedOnConfiguration.StallTurn - currentBoardState.CurrentRound;

            if (remainingTurns == 1)
            {
                this.stallBannerText.text = $"No Connections For: 1 More Turn";
            }
            else
            {
                this.stallBannerText.text = $"No Connections For: {remainingTurns} More Turns";
            }
        }

        public void Clear(PlayerSide _) => this.stallBannerGO.SetActive(false);

        public void CallAttention() => this.curTimeForAttentionState = this.timeForAttentionState;

        private void Update()
        {
            if (this.curTimeForAttentionState <= 0)
            {
                this.colorable.color = this.neutralColor;
                return;
            }

            this.curTimeForAttentionState -= Time.deltaTime;
            this.colorable.color = Color.Lerp(this.neutralColor, this.attentionColor, this.curTimeForAttentionState / this.timeForAttentionState);
        }
    }
}
