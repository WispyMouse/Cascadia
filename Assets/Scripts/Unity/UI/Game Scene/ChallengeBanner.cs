namespace Cascadia.Unity.UI
{
    using System;
    using System.Collections.Generic;
    using Cascadia.DataStructures;
    using TMPro;
    using UnityEngine;
    using UnityEngine.Assertions;
    using UnityEngine.UI;

    public class ChallengeBanner : MonoBehaviour
    {
        [Header("Scriptable Objects")]
        [SerializeReference]
        private BoardGameListener gameListener;

        [Header("Scene Managers")]
        [SerializeReference]
        AwardWatcher awardWatcher;

        [Header("Internal Components")]
        [SerializeReference]
        private Transform bannerParent;
        [SerializeReference]
        private Image award;
        [SerializeReference]
        private TMP_Text challengeTitle;

        [Header("Data Resources")]
        [SerializeField]
        private List<Sprite> clearSprites = new();

        private void Awake()
        {
            this.gameListener.OnCurrentEventsChanged += this.RegisterCallbacks;
            this.bannerParent.gameObject.SetActive(false);
        }

        private void Start()
        {
            if (!PersistentGameConfiguration.Singleton.ChallengeIsSet)
            {
                this.bannerParent.gameObject.SetActive(false);
                return;
            }

            this.awardWatcher.OnChallengeReward += async () => await this.UpdateIcon();
        }

        private void RegisterCallbacks(BoardStateEvents events)
        {
            events.OnGameStart += this.Hide;
        }

        private async Awaitable UpdateIcon()
        {
            if (!PersistentGameConfiguration.Singleton.ChallengeIsSet)
            {
                return;
            }

            const string message = "Expecting current challenge to be set, because the flag suggests it is set.";
            Assert.IsNotNull(PersistentGameConfiguration.Singleton.CurrentChallenge, message);

            this.bannerParent.gameObject.SetActive(true);
            this.challengeTitle.text = PersistentGameConfiguration.Singleton.CurrentChallenge.ChallengeName;
            int clearCount = await SaveGameManager.Singleton.GetClearCount(PersistentGameConfiguration.Singleton.CurrentChallenge);
            this.UpdateIconForClearCount(clearCount);
        }

        public void UpdateIconForClearCount(int clearCount)
        {
            this.award.gameObject.SetActive(clearCount > 0);

            if (clearCount > 0)
            {
                int clampedIndex = Math.Min(clearCount - 1, this.clearSprites.Count);
                this.award.sprite = this.clearSprites[clampedIndex];
            }
        }

        private void Hide(BoardState _)
        {
            this.bannerParent.gameObject.SetActive(false);
        }
    }
}
