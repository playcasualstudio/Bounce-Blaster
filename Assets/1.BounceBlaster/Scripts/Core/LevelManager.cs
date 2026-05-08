using System;
using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class LevelManager : MonoBehaviour
    {
        [Serializable]
        public struct LevelDefinition
        {
            public int levelIndex;
            public float spawnRateMultiplier;
            public float ballHpMultiplier;
            public int maxActiveBalls;
            public int totalBallsThisLevel;
            public int levelScoreMultiplier;
        }

        public static LevelManager Instance { get; private set; }

        [Header("Levels")]
        [SerializeField] private LevelDefinition[] levels;

        public event Action<int> LevelStarted;
        public event Action<int> LevelCompleted;

        public int CurrentLevelNumber => Mathf.Max(1, _levelNumber);
        public int TotalBallsThisLevel => Mathf.Max(1, _totalBallsThisLevel);
        public int DestroyedBallsCount => _destroyedBallsCount;
        public float Progress01 => Mathf.Clamp01((float)_destroyedBallsCount / Mathf.Max(1, _totalBallsThisLevel));

        public float SpawnRateMultiplier => _current.spawnRateMultiplier;
        public float BallHpMultiplier => _current.ballHpMultiplier;
        public int MaxActiveBalls => _current.maxActiveBalls;
        public int LevelScoreMultiplier => Mathf.Max(1, _current.levelScoreMultiplier);

        private int _levelNumber = 1;
        private bool _running;
        private LevelDefinition _current;
        private int _destroyedBallsCount;
        private int _totalBallsThisLevel;

        private const string CURRENT_LEVEL_KEY = "CurrentLevel";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            ASGameEvents.OnBallDestroyed += OnBallDestroyed;
        }

        private void OnDisable()
        {
            ASGameEvents.OnBallDestroyed -= OnBallDestroyed;
        }

        public void BeginFromLevel1()
        {
            _levelNumber = LoadCurrentLevel();
            StartLevel(_levelNumber);
        }

        public void StartNextLevel()
        {
            _levelNumber++;
            SaveCurrentLevel();
            StartLevel(_levelNumber);
        }

        public void AppleNextLevel()
        {
            _levelNumber++;
            SaveCurrentLevel();
        }

        private void StartLevel(int levelNumber)
        {
            _current = ResolveLevel(levelNumber);
            _running = true;
            _destroyedBallsCount = 0;
            _totalBallsThisLevel = Mathf.Max(1, _current.totalBallsThisLevel);
            LevelStarted?.Invoke(CurrentLevelNumber);
        }

        private void CompleteLevel()
        {
            if (!_running) return;
            _running = false;
            LevelCompleted?.Invoke(CurrentLevelNumber);
        }

        private void OnBallDestroyed(BallData _)
        {
            if (!_running) return;
            if (ASGameManager.Instance == null) return;
            if (ASGameManager.Instance.State != ASRuntimeState.Playing) return;

            _destroyedBallsCount++;
            if (_destroyedBallsCount >= _totalBallsThisLevel)
                CompleteLevel();
        }

        public int LoadCurrentLevel()
        {
            return PlayerPrefs.GetInt(CURRENT_LEVEL_KEY, 1);
        }

        public void SaveCurrentLevel()
        {
            PlayerPrefs.SetInt(CURRENT_LEVEL_KEY, _levelNumber);
            PlayerPrefs.Save();
        }

        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey(CURRENT_LEVEL_KEY);
            PlayerPrefs.Save();
            _levelNumber = 1;
        }

        private LevelDefinition ResolveLevel(int levelNumber)
        {
            if (levels != null && levels.Length > 0)
            {
                int idx = Mathf.Clamp(levelNumber - 1, 0, levels.Length - 1);
                var def = levels[idx];
                def.levelIndex = levelNumber;
                def.spawnRateMultiplier = Mathf.Max(0.01f, def.spawnRateMultiplier);
                def.ballHpMultiplier = Mathf.Max(0.01f, def.ballHpMultiplier);
                def.maxActiveBalls = Mathf.Max(1, def.maxActiveBalls);
                def.totalBallsThisLevel = Mathf.Max(1, def.totalBallsThisLevel);
                def.levelScoreMultiplier = Mathf.Max(1, def.levelScoreMultiplier);
                return def;
            }

            return new LevelDefinition
            {
                levelIndex = levelNumber,
                spawnRateMultiplier = 1f,
                ballHpMultiplier = 1f,
                maxActiveBalls = 8,
                totalBallsThisLevel = 25,
                levelScoreMultiplier = 1
            };
        }
    }
}

