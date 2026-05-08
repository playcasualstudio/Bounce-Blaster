using System;
using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class ASUIRoot : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private GameObject gameOverPanel;

        private void OnEnable()
        {
            ASGameEvents.GameStarted += OnGameStarted;
            ASGameEvents.GameOver += OnGameOver;
            ASGameEvents.PlayerRevived += OnPlayerRevived;
            ASGameEvents.CoinsChanged += OnCoinsChanged;
            ASGameEvents.ShopOpened += OnShopOpened;
            ASGameEvents.ShopClosed += OnShopClosed;
            ASGameEvents.GamePaused += OnGamePaused;
            ASGameEvents.GameResumed += OnGameResumed;
        }

        private void OnDisable()
        {
            ASGameEvents.GameStarted -= OnGameStarted;
            ASGameEvents.GameOver -= OnGameOver;
            ASGameEvents.PlayerRevived -= OnPlayerRevived;
            ASGameEvents.CoinsChanged -= OnCoinsChanged;
            ASGameEvents.ShopOpened -= OnShopOpened;
            ASGameEvents.ShopClosed -= OnShopClosed;
            ASGameEvents.GamePaused -= OnGamePaused;
            ASGameEvents.GameResumed -= OnGameResumed;
        }


        private void Start()
        {
            Refresh();
        }

        public void Refresh()
        {
            var state = ASGameManager.Instance != null ? ASGameManager.Instance.State : ASRuntimeState.Menu;
            SetPanels(state);
        }

        private void SetPanels(ASRuntimeState state)
        {
            if (menuPanel != null) menuPanel.SetActive(state == ASRuntimeState.Menu);
            if (hudPanel != null) hudPanel.SetActive(state == ASRuntimeState.Playing);
            if (shopPanel != null) shopPanel.SetActive(state == ASRuntimeState.Shop);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == ASRuntimeState.GameOver);
            if (pausePanel != null) pausePanel.SetActive(state == ASRuntimeState.Pause);
        }

        private void OnShopOpened()
        {
            SetPanels(ASRuntimeState.Shop);
        }

        private void OnShopClosed()
        {
            SetPanels(ASRuntimeState.Menu);
        }

        private void OnGameStarted()
        {
            SetPanels(ASRuntimeState.Playing);
        }

        private void OnGameOver()
        {
            SetPanels(ASRuntimeState.GameOver);
        }

        private void OnPlayerRevived()
        {
            SetPanels(ASRuntimeState.Playing);
        }

        private void OnGamePaused()
        {
            Debug.Log("Game paused, showing pause panel");
            SetPanels(ASRuntimeState.Pause);
        }

        private void OnGameResumed()
        {
            if (ASGameManager.Instance != null && ASGameManager.Instance.State == ASRuntimeState.Pause)
            {
                Debug.Log("Game resumed, showing HUD panel");
                SetPanels(ASRuntimeState.Playing);
            }
        }

        private void OnCoinsChanged(int _)
        {
            // Panels don't depend on coins, but this keeps UI responsive if you start in menu/shop.
        }
    }
}

