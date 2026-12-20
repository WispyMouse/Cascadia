namespace Cascadia.Unity.UI.GameScene
{
    using Cascadia.DataStructures;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class TurnIndicator : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener gameListener;

        [Header("Scene Managers")]
        [SerializeReference]
        private GameConductor gameConductor;

        [Header("Internal Components")]
        [SerializeReference]
        private TMP_Text turnOrderText;
        [SerializeReference]
        private Image currentTurnImage;

        private void Awake()
        {
            this.gameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnPlayerStartTurn += this.OnPlayerTurn;
        }

        private void OnPlayerTurn(BoardState boardState, PlayerSide playerSide)
        {
            this.turnOrderText.text = $"Round {boardState.CurrentRound}";

            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(playerSide);
            profile.AssignSpriteWhenReady(this.currentTurnImage);
        }
    }
}
