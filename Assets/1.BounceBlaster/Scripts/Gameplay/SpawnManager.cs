using System.Collections;
using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class SpawnManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private LevelManager levelManager;

        [Header("Spawn Area")]
        [SerializeField] private float topSpawnPadding = 1.0f;
        [SerializeField] private float sidePadding = 0.75f;

        [Header("Base Spawn (scaled by level)")]
        [SerializeField] private float baseSpawnInterval = 1.2f;
        [SerializeField] private int baseBallHp = 10;
        [SerializeField] private float baseSpeedMultiplier = 1.0f;

        private Coroutine _loop;

        private void Awake()
        {
            if (gameplayCamera == null) gameplayCamera = Camera.main;
            if (levelManager == null) levelManager = LevelManager.Instance;
        }

        public void BeginNewGame()
        {
            Stop();
            BallRegistry.Reset();
            _loop = StartCoroutine(SpawnLoop());
        }

        public void BeginLevel()
        {
            Stop();
            _loop = StartCoroutine(SpawnLoop());
        }

        public void Stop()
        {
            if (_loop != null)
                StopCoroutine(_loop);
            _loop = null;
        }

        private IEnumerator SpawnLoop()
        {
            // Small delay so pooling + refs are ready.
            yield return null;

            while (true)
            {
                if (levelManager == null) levelManager = LevelManager.Instance;
                float spawnRateMult = levelManager != null ? levelManager.SpawnRateMultiplier : 1f;
                int maxBalls = levelManager != null ? levelManager.MaxActiveBalls : int.MaxValue;

                if (BallRegistry.ActiveBallCount < maxBalls)
                    SpawnLargeBall();

                float interval = baseSpawnInterval / Mathf.Max(0.01f, spawnRateMult);
                yield return new WaitForSeconds(interval);
            }
        }

        private void SpawnLargeBall()
        {
            if (PoolManager.Instance == null) return;

            var b = ScreenBounds2D.GetWorldBounds(gameplayCamera, zPlane: 0f);
            float x = Random.Range(b.min.x + sidePadding, b.max.x - sidePadding);
            float y = b.max.y - topSpawnPadding;

            float hpMult = levelManager != null ? levelManager.BallHpMultiplier : 1f;
            int hp = Mathf.Max(1, Mathf.RoundToInt(baseBallHp * Mathf.Max(0.01f, hpMult)));
            float speedMult = Mathf.Max(0.1f, baseSpeedMultiplier);

            var ball = PoolManager.Instance.Spawn<BallController>(
                ASConsts.PoolIdBallLarge,
                new Vector3(x, y, 0f),
                Quaternion.identity
            );
            ball?.RandomizeColorType();
            ball?.Init(BallSize.Large, hp, speedMult);
        }
    }
}

