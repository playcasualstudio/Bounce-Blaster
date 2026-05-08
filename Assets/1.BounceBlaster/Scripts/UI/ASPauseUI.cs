using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcadeSurvival
{
    public class ASPauseUI : MonoBehaviour
    {
        public void ResumeGame()
        {
            if (ASGameManager.Instance == null || ASGameManager.Instance.State != ASRuntimeState.Pause) return;
            Time.timeScale = 1f;
            ASGameEvents.RaiseGameResumed();
            // gameObject.SetActive(false);
        }

        public void Retry()
        {
            if (ASGameManager.Instance == null) return;
            Time.timeScale = 1f;
            ASGameManager.Instance.StartGame(); // This resets everything and starts gameplay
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
