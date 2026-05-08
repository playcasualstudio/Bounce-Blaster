using UnityEngine;

namespace ArcadeSurvival
{
    [RequireComponent(typeof(Collider2D))]
    [DisallowMultipleComponent]
    public sealed class CoinController : MonoBehaviour, IPoolable
    {
        [SerializeField] private int value = 1;
        [SerializeField] private float lifeSeconds = 8f;
        [SerializeField] private float magnetSpeed = 10f;
        [SerializeField] private float magnetDelay = 0.15f;

        private float _life;
        private float _magnetT;

        public void Init(int value)
        {
            this.value = Mathf.Max(1, value);
        }

        private void Update()
        {
            _life += Time.deltaTime;
            _magnetT += Time.deltaTime;

            if (_life >= lifeSeconds)
            {
                Despawn();
                return;
            }

            if (_magnetT < magnetDelay) return;
            var cannon = FindCannon();
            if (cannon == null) return;

            transform.position = Vector3.MoveTowards(
                transform.position,
                cannon.position,
                magnetSpeed * Time.deltaTime
            );
        }

        private Transform FindCannon()
        {
            if (ASGameManager.Instance == null) return null;
            // Cannon is usually near bottom and visible; keep lookup cheap by caching at scene level in your setup.
            // For now we do a single Find when needed.
            return ASSceneRefs.CannonTransform;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled) return;
            if (ASSceneRefs.CannonCollider != null && other == ASSceneRefs.CannonCollider)
            {
                Collect();
                return;
            }

            if (other.TryGetComponent<CannonController>(out _))
                Collect();
        }

        private void Collect()
        {
            UpgradeManager.Instance?.AddCoins(value);
            Despawn();
        }

        public void OnSpawned()
        {
            _life = 0f;
            _magnetT = 0f;
            value = 1;
        }

        public void OnDespawned()
        {
        }

        private void Despawn()
        {
            if (PoolManager.Instance != null)
                PoolManager.Instance.Despawn(gameObject);
            else
                Destroy(gameObject);
        }
    }
}

