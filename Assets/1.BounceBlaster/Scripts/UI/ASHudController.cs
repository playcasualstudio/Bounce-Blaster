using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ArcadeSurvival
{
    public sealed class ASHudController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private GameObject winPanel;

        private void OnEnable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LevelStarted += OnLevelStarted;
                LevelManager.Instance.LevelCompleted += OnLevelCompleted;
            }

            ASGameEvents.OnBallDestroyed += OnBallDestroyed;
        }

        private void OnDisable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LevelStarted -= OnLevelStarted;
                LevelManager.Instance.LevelCompleted -= OnLevelCompleted;
            }

            ASGameEvents.OnBallDestroyed -= OnBallDestroyed;
        }

        private void OnLevelStarted(int levelNumber)
        {
            if (winPanel != null)
                winPanel.SetActive(false);

            if (levelText != null)
                levelText.text = $"Level {levelNumber}";

            RefreshProgressAndScore();
        }

        private void OnLevelCompleted(int levelNumber)
        {
            if (winPanel != null)
                winPanel.SetActive(true);
        }

        private void OnBallDestroyed(BallData _)
        {
            RefreshProgressAndScore();
        }

        private void RefreshProgressAndScore()
        {
            var gm = ASGameManager.Instance;
            var lm = LevelManager.Instance;
            if (gm == null || lm == null) return;

            if (progressBar != null)
                progressBar.value = lm.Progress01;

            // Reuse the existing "timeText" field to show score (no time-based HUD anymore).
            if (timeText != null)
                timeText.text = $"Score: {gm.Score}";
        }

        public void OnClickPause()
        {
            Time.timeScale = 0f;
            ASGameManager.Instance?.OpenPause();
        }

        public void OnClickMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}
