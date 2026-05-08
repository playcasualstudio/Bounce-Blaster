using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ArcadeSurvival
{
    public sealed class ASGameOverUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private Button reviveButton;

        private void OnEnable()
        {
            ASGameEvents.GameOver += OnGameOver;
            ASGameEvents.PlayerRevived += OnPlayerRevived;
        }

        private void OnDisable()
        {
            ASGameEvents.GameOver -= OnGameOver;
            ASGameEvents.PlayerRevived -= OnPlayerRevived;
        }

        private void OnGameOver()
        {
            if (finalScoreText != null && ASGameManager.Instance != null)
                finalScoreText.text = $"Score: {ASGameManager.Instance.Score}";

            RefreshReviveButton();
        }

        private void OnPlayerRevived()
        {
            RefreshReviveButton();
        }

        private void RefreshReviveButton()
        {
            if (reviveButton == null) return;
            reviveButton.interactable = ASGameManager.Instance != null && ASGameManager.Instance.CanRevive;
        }

        public void OnClickRetry()
        {
            if (ASGameManager.Instance == null) return;
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
            ASGameManager.Instance.StartGame();
        }

        public void OnClickWatchAdToRevive()
        {
            if (ASGameManager.Instance == null || !ASGameManager.Instance.CanRevive) return;

            // Prevent double-taps / abuse while ad is showing.
            if (reviveButton != null) reviveButton.interactable = false;

            AdsManager.Instance.ShowRewarded(() =>
            {
                ASGameManager.Instance?.RevivePlayer();
            });
        }

        public void GoHome()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);

            // ASGameEvents.RaiseGoMenu();
            // ASGameManager.Instance?.CloseShopToMenu();
        }
    }
}

