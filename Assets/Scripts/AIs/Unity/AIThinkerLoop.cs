namespace Cascadia.Unity.UI
{
    using System.Collections;
    using Cascadia.AIs;
    using Cascadia.DataStructures;
    using Cascadia.Unity.UI.GameScene;
    using UnityEngine;

    public class AIThinkerLoop : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener gameListener;

        [Header("Scene Managers")]
        [SerializeReference]
        private GameConductor gameConductor;

        private Coroutine thinkingCoroutine { get; set; }

        public float TimeForAIToThinkBase = .1f;
        public AnimationCurve TimeForAIToThinkAdditionalSeconds;
        public AnimationCurve AdditionalTimeDuringCascade;

        private void Awake()
        {
            this.gameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnPlayerStartTurn += this.OnTurnStarted;
        }

        private void OnDisable()
        {
            if (this.thinkingCoroutine != null)
            {
                this.StopCoroutine(this.thinkingCoroutine);
            }
        }

        private void OnTurnStarted(BoardState boardState, PlayerSide toAct)
        {
            if (this.thinkingCoroutine != null)
            {
                this.StopCoroutine(this.thinkingCoroutine);
                this.thinkingCoroutine = null;
            }

            if (!boardState.AnyEmptySpots())
            {
                return;
            }

            if (boardState.CurrentGameState == BoardState.GameStateEnum.End)
            {
                return;
            }

            // If this side has been eliminated, skip them
            if (!boardState.IsTurnOrderStillInGame(toAct))
            {
                return;
            }

            // If there are no possible moves, do nothing
            if (!boardState.AnyEmptySpots())
            {
                return;
            }

            // If the current player is human, do nothing
            // Everything below here is AI thinking
            if (!toAct.IsAI)
            {
                return;
            }

            if (this.thinkingCoroutine != null)
            {
                Debug.Log($"Instructed to stop coroutine for thinking. This suggests we were told to make another AI turn action too early.", this);
                this.StopCoroutine(this.thinkingCoroutine);
            }

            this.thinkingCoroutine = this.StartCoroutine(this.AIThinksAndTakesTurn(boardState, toAct));
        }

        private IEnumerator AIThinksAndTakesTurn(BoardState boardState, PlayerSide toAct)
        {
            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(toAct);

            float randomWait = this.TimeForAIToThinkAdditionalSeconds.Evaluate(Random.Range(0, 1f));

            if (boardState.CurrentGameState == BoardState.GameStateEnum.Cascade)
            {
                randomWait += this.AdditionalTimeDuringCascade.Evaluate(Random.Range(0, 1f));
            }

            PlayerProfile playerProfile = PersistentGameConfiguration.Singleton.GetPlayerProfile(toAct);
            Debug.Log($"({playerProfile.AICore.name}) Starting to think for {profile.PlayerName} profile index {profile.Index} turn order {toAct.TurnOrderIndex}, waiting {randomWait} seconds...", this);

            // TODO: Find a good programmatic way to always utilize animation speed
            // instead of needing to remember to include it everywhere
            yield return new WaitForSeconds((this.TimeForAIToThinkBase + randomWait) * PersistentGameConfiguration.Singleton.AnimationSpeedModifier);

            if (boardState.CurrentGameState == BoardState.GameStateEnum.End)
            {
                yield break;
            }

            this.thinkingCoroutine = null;

            AICore core = playerProfile.AICore;
            if (core.AutoPlay)
            {
                Coordinate? move =
                playerProfile.AICore
                .DetermineMove(toAct, boardState);

                if (!move.HasValue)
                {
                    Debug.LogError($"AICore {playerProfile.AICore.name} has determined no valid move available.");
                }

#if UNITY_EDITOR
                MoveCommandConsequences command = boardState.GenerateConsequencesFromMoveCommand(new MoveCommand(toAct, move.Value));
                Debug.Log($"({PersistentGameConfiguration.Singleton.GetPlayerProfile(toAct).AICore.name}) Making move at {move}, expecting {command.ConnectionsMade.Count} connections", this);
#endif

                this.gameConductor.ChooseCell(move.Value);
            }
            else
            {
                Debug.Log($"AICore {this.name} has AutoPlay off, so the AI will terminate making moves here now.");
            }
        }
    }
}
