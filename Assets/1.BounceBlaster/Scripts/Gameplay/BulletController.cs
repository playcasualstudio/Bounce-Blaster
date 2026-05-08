using UnityEngine;

namespace ArcadeSurvival
{
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class BulletController : MonoBehaviour, IPoolable
    {
        [SerializeField] private float maxLifetime = 2.5f;
        [SerializeField] private Rigidbody2D rb;

        private int _damage;
        private float _life;

        private void Reset()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
        }

        public void Fire(int damage, Vector2 velocity)
        {
            _damage = Mathf.Max(1, damage);
            rb.velocity = velocity;
        }

        private void Update()
        {
            _life += Time.deltaTime;
            if (_life >= maxLifetime)
                Despawn();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled) return;

            if (other.TryGetComponent<BallController>(out var ball))
            {
                ball.TakeDamage(_damage);
                Despawn();
            }
            else if (!other.isTrigger)
            {
                Despawn();
            }
        }

        public void OnSpawned()
        {
            _life = 0f;
            _damage = 1;
            if (rb != null) rb.velocity = Vector2.zero;
        }

        public void OnDespawned()
        {
            if (rb != null) rb.velocity = Vector2.zero;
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

