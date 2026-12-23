namespace Cascadia.Unity.UI
{
    using Cascadia.DataStructures;
    using UnityEngine;

    /// <summary>
    /// Listens to gameplay events and rewards the player appropriately.
    /// </summary>
    public class AwardWatcher : MonoBehaviour
    {
        public delegate void OnChallengeRewardDelegate();
        public event OnChallengeRewardDelegate OnChallengeReward;

        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener boardGameListener;

        /// <summary>
        /// When a player starts a challenge game, they can only be awarded *one* win.
        /// If a player uses an undo, they shouldn't be awarded additional wins.
        /// </summary>
        private bool canAwardChallengeWin { get; set; } = true;

        private void Awake()
        {
            this.boardGameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnGameStart += this.AllowAwardChallengeWin;
            events.OnGameConclusion += async side => await this.TryAwardChallengeWin(side);
        }

        private async Awaitable TryAwardChallengeWin(PlayerSide turn)
        {
            // No challenge, no wins
            if (!PersistentGameConfiguration.Singleton.ChallengeIsSet)
            {
                return;
            }

            // Not in a state to award challenge win
            if (!this.canAwardChallengeWin)
            {
                return;
            }

            // Tied game, no win to award
            if (turn == null)
            {
                return;
            }

            PlayerProfile winner = PersistentGameConfiguration.Singleton.GetPlayerProfile(turn);

            // If there is somehow no profile, skip
            if (winner == null)
            {
                return;
            }

            // We never award AI for winning!
            if (winner.IsAI)
            {
                return;
            }

            this.canAwardChallengeWin = true;
            await SaveGameManager.Singleton.SaveChallengeWin(PersistentGameConfiguration.Singleton.CurrentChallenge);

            this.OnChallengeReward?.Invoke();
        }

        private void AllowAwardChallengeWin(BoardState _)
        {
            this.canAwardChallengeWin = true;
        }
    }
}
