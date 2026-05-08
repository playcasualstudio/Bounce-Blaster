using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcadeSurvival
{
    public sealed class ASWinUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelCompleteText;
        [SerializeField] private TextMeshProUGUI scoreText;

        private int baseReward = 100; // ممكن تربطه لاحقًا بالنظام

        private void OnEnable()
        {
            if (ASGameManager.Instance != null)
            {
                if (levelCompleteText != null && LevelManager.Instance != null)
                    levelCompleteText.text = $"Level {LevelManager.Instance.CurrentLevelNumber} Complete";

                if (scoreText != null)
                    scoreText.text = $"Score: 0";
            }
        }

        // 🎁 Reward عادي
        public void ClaimReward()
        {
            int reward = CalculateReward();

            AddCoins(reward);
            NextLevel();

            Debug.Log($"Reward Claimed: {reward}");
        }

        // 📺 Reward ×2 (Ad)
        public void ClaimRewardWithAd()
        {
            int reward = CalculateReward() * 2;

            // هنا تحط Rewarded Ad لاحقًا
            AdsManager.Instance.ShowRewarded(() =>
                {
                    AddCoins(reward);
                    NextLevel();
                }
            );

            Debug.Log($"Ad Reward Claimed: {reward}");
        }

        private int CalculateReward()
        {
            if (LevelManager.Instance == null)
                return baseReward;

            return baseReward + (LevelManager.Instance.CurrentLevelNumber * 20);
        }

        private void AddCoins(int amount)
        {
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance?.AddCoins(amount);
            }
        }

        public void NextLevel()
        {
            if (ASGameManager.Instance == null) return;
            Time.timeScale = 1f;
            LevelManager.Instance.AppleNextLevel();
            SceneManager.LoadScene(0);

            // ASGameManager.Instance.StartGame();
        }

        public void GoHome()
        {
            if (ASGameManager.Instance == null) return;
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}