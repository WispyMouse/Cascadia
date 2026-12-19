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

        public GameConductor GameConductor;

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

        private void OnTurnStarted(BoardState _, PlayerSide turn, int roundNumber)
        {
            if (this.thinkingCoroutine != null)
            {
                this.StopCoroutine(this.thinkingCoroutine);
                this.thinkingCoroutine = null;
            }

            if (!this.GameConductor.CurrentBoardState.AnyEmptySpots())
            {
                return;
            }

            if (this.GameConductor.CurrentBoardState == null || this.GameConductor.CurrentBoardState.CurrentGameState == BoardState.GameStateEnum.End)
            {
                return;
            }

            // If this side has been eliminated, skip them
            if (!this.GameConductor.CurrentBoardState.IsTurnOrderStillInGame(turn.TurnOrderIndex))
            {
                return;
            }

            // If there are no possible moves, do nothing
            if (!this.GameConductor.CurrentBoardState.AnyEmptySpots())
            {
                return;
            }

            // If the current player is human, do nothing
            // Everything below here is AI thinking
            if (!turn.IsAI)
            {
                return;
            }

            if (this.thinkingCoroutine != null)
            {
                Debug.Log($"Instructed to stop coroutine for thinking. This suggests we were told to make another AI turn action too early.", this);
                this.StopCoroutine(this.thinkingCoroutine);
            }

            this.thinkingCoroutine = this.StartCoroutine(this.AIThinksAndTakesTurn());
        }

        private IEnumerator AIThinksAndTakesTurn()
        {
            PlayerSide side = this.GameConductor.CurrentBoardState.CurrentPlayerSide;
            PlayerProfile profile = PersistentGameConfiguration.Singleton.GetPlayerProfile(side);

            float randomWait = this.TimeForAIToThinkAdditionalSeconds.Evaluate(Random.Range(0, 1f));

            if (this.GameConductor.CurrentBoardState.CurrentGameState == BoardState.GameStateEnum.Cascade)
            {
                randomWait += this.AdditionalTimeDuringCascade.Evaluate(Random.Range(0, 1f));
            }

            Debug.Log($"({PersistentGameConfiguration.Singleton.GetPlayerProfile(side).AICore.name}) Starting to think for {profile.PlayerName} profile index {profile.Index} turn order {side.TurnOrderIndex}, waiting {randomWait} seconds...", this);

            // TODO: Find a good programmatic way to always utilize animation speed
            // instead of needing to remember to include it everywhere
            yield return new WaitForSeconds((this.TimeForAIToThinkBase + randomWait) * PersistentGameConfiguration.Singleton.AnimationSpeedModifier);

            if (this.GameConductor.CurrentBoardState.CurrentGameState == BoardState.GameStateEnum.End)
            {
                yield break;
            }

            this.thinkingCoroutine = null;

            AICore core = PersistentGameConfiguration.Singleton.GetPlayerProfile(side).AICore;
            if (core.AutoPlay)
            {
                Coordinate? move =
                PersistentGameConfiguration.Singleton.GetPlayerProfile(side).AICore
                .DetermineMove(side, this.GameConductor.CurrentBoardState);

                if (!move.HasValue)
                {
                    Debug.LogError($"AICore {PersistentGameConfiguration.Singleton.GetPlayerProfile(side).AICore.name} has determined no valid move available.");
                }

#if UNITY_EDITOR
                MoveCommandConsequences command = this.GameConductor.CurrentBoardState.GenerateConsequencesFromMoveCommand(new MoveCommand(side, move.Value));
                Debug.Log($"({PersistentGameConfiguration.Singleton.GetPlayerProfile(side).AICore.name}) Making move at {move}, expecting {command.ConnectionsMade.Count} connections", this);
#endif

                this.GameConductor.ChooseCell(move.Value);
            }
            else
            {
                Debug.Log($"AICore {this.name} has AutoPlay off, so the AI will terminate making moves here now.");
            }
        }
    }
}
