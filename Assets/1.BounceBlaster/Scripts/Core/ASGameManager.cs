using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace ArcadeSurvival
{
    public sealed class ASGameManager : MonoBehaviour
    {
        public static ASGameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private CannonController cannon;
        [SerializeField] private SpawnManager spawnManager;
        [SerializeField] private LevelManager levelManager;

        [Header("State")]
        [SerializeField] private ASRuntimeState initialState = ASRuntimeState.Menu;

        public ASRuntimeState State { get; private set; }
        public int Score { get; private set; }

        [Header("Score (per destroyed ball)")]
        [SerializeField] private int size3Value = 30; // Large
        [SerializeField] private int size2Value = 20; // Medium
        [SerializeField] private int size1Value = 10; // Small

        [SerializeField] private float invincibilityDelay = 2.5f;

        private bool _reviveUsedThisRun;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (levelManager == null) levelManager = LevelManager.Instance;
        }

        private void OnEnable()
        {
            ASGameEvents.OnBallDestroyed += OnBallDestroyed;
        }

        private void OnDisable()
        {
            ASGameEvents.OnBallDestroyed -= OnBallDestroyed;
        }

        private void Start()
        {
            SetState(initialState);
        }

        public void StartGame()
        {
            Score = 0;
            _reviveUsedThisRun = false;
            SetState(ASRuntimeState.Playing);
            ASGameEvents.RaiseGameStarted();
            if (levelManager == null) levelManager = LevelManager.Instance;
            if (levelManager != null)
            {
                levelManager.LevelCompleted -= OnLevelCompleted;
                levelManager.LevelCompleted += OnLevelCompleted;
                levelManager.BeginFromLevel1();
            }

            spawnManager?.BeginNewGame();
            cannon?.EnableGameplay(true);
        }

        public bool CanRevive => State == ASRuntimeState.GameOver && !_reviveUsedThisRun;

        public void OpenShop()
        {
            SetState(ASRuntimeState.Shop);
            ASGameEvents.RaiseShopOpened();

            cannon?.EnableGameplay(false);
        }

        public void CloseShopToMenu()
        {
            SetState(ASRuntimeState.Menu);
            ASGameEvents.RaiseShopClosed();

            cannon?.EnableGameplay(false);
        }

        public void OpenPause()
        {
            if (State != ASRuntimeState.Playing) return; // Prevent pause during win/lose
            SetState(ASRuntimeState.Pause);
            ASGameEvents.RaiseGamePaused();
            Time.timeScale = 0f;
        }

        public void TriggerGameOver()
        {
            if (State != ASRuntimeState.Playing) return;
            SetState(ASRuntimeState.GameOver);
            ASGameEvents.RaiseGameOver();
            AdsManager.Instance?.TryShowInterstitialAdOnGameOver();
            StopAllGameplaySystems();
        }

        public void RevivePlayer()
        {
            if (!CanRevive) return;

            if (cannon.gameObject.GetComponent<Animation>() != null)
            {
                Debug.Log("Player revived via ad reward");
                cannon.gameObject.GetComponent<Animation>()?.Play("ReviveFlash");
            }

            _reviveUsedThisRun = true;

            // Resume time and physics after complete game over pause.
            Time.timeScale = 1f;

            // Restore core runtime state only.
            SetState(ASRuntimeState.Playing);

            // Re-enable cannon colliders if they were disabled at game over.
            if (cannon != null)
            {
                var colliders = cannon.GetComponentsInChildren<Collider2D>();
                foreach (var col in colliders)
                    col.enabled = true;
            }

            // Reset the one-time game over trigger and enable temporary invincibility.
            var hitbox = cannon?.GetComponentInChildren<CannonHitbox>();
            if (hitbox != null)
            {
                hitbox.ResetGameOverFlag();
                hitbox.ActivateInvincibility(invincibilityDelay);
            }

            // Restore player controls without restarting or recreating stage elements.
            cannon?.EnableGameplay(true);

            if (levelManager == null) levelManager = LevelManager.Instance;

            // Notify UI/gameplay systems to refresh after revive.
            ASGameEvents.RaisePlayerRevived();
        }

        private void StopAllGameplaySystems()
        {
            // Disable cannon gameplay (stops shooting and movement)
            cannon?.EnableGameplay(false);

            // Stop time to freeze gameplay updates.
            Time.timeScale = 0f;

            // Disable cannon collider to prevent further collisions
            if (cannon != null)
            {
                var colliders = cannon.GetComponentsInChildren<Collider2D>();
                foreach (var col in colliders)
                    col.enabled = false;
            }

            // Stop all active coroutines and invokes on the game manager only.
            StopAllCoroutines();
            CancelInvoke();
        }

        private void SetState(ASRuntimeState state)
        {
            State = state;
        }

        private void OnLevelCompleted(int levelNumber)
        {
            StopAllGameplaySystems();
            // Note: LevelManager will raise LevelCompleted, but we don't change state here
            // Win UI will handle next level or homeaying) return;
            spawnManager?.Stop();
            cannon?.EnableGameplay(false);
        }

        public void ContinueToNextLevel()
        {
            if (State != ASRuntimeState.Playing) return;
            if (levelManager == null) levelManager = LevelManager.Instance;
            if (levelManager == null) return;

            levelManager.StartNextLevel();
            spawnManager?.BeginLevel();
            cannon?.EnableGameplay(true);
        }

        private void OnBallDestroyed(BallData data)
        {
            if (State != ASRuntimeState.Playing) return;

            int value = data.Size switch
            {
                BallSize.Large => size3Value,
                BallSize.Medium => size2Value,
                BallSize.Small => size1Value,
                _ => size1Value
            };

            int mult = levelManager != null ? levelManager.LevelScoreMultiplier : 1;
            Score += Mathf.Max(0, value) * Mathf.Max(1, mult);
        }
    }
}

