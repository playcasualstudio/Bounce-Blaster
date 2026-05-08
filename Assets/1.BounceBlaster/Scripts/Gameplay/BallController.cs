using UnityEngine;
using TMPro;

namespace ArcadeSurvival
{
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class BallController : MonoBehaviour, IPoolable
    {
        public enum BallColorType
        {
            Red,
            Blue,
            Green
        }

        [Header("Runtime (read-only)")]
        [SerializeField] private BallSize size;
        [SerializeField] private int maxHp = 5;
        [SerializeField] private int hp;
        [SerializeField] public BallColorType colorType;

        [Header("Physics")]
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private float minStartSpeed = 3.5f;
        [SerializeField] private float maxStartSpeed = 6.5f;
        [SerializeField] private float splitImpulse = 3.0f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite redSprite;
        [SerializeField] private Sprite blueSprite;
        [SerializeField] private Sprite greenSprite;

        [Header("Drops")]
        [SerializeField] private Vector2Int smallCoinDropRange = new Vector2Int(1, 3);

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI hpDisplay;

        private float _speedMultiplier = 1f;

        private void Reset()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 1f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void OnEnable()
        {
            BallRegistry.Register();
        }

        private void OnDisable()
        {
            BallRegistry.Unregister();
        }

        public void Init(BallSize newSize, int newMaxHp, float speedMultiplier)
        {
            size = newSize;
            maxHp = Mathf.Max(1, newMaxHp);
            hp = maxHp;
            _speedMultiplier = Mathf.Max(0.1f, speedMultiplier);
            ApplyRandomStartVelocity();
            ApplyColorSprite();
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0) return;
            hp -= amount;
            UpdateHpDisplay();

            if (PoolManager.Instance != null)
                PoolManager.Instance.Spawn(ASConsts.PoolIdHitFx, transform.position, Quaternion.identity);

            if (hp <= 0)
                Die();
        }

        private void Die()
        {
            ASGameEvents.RaiseOnBallDestroyed(new BallData(size));

            if (size == BallSize.Large)
                ScreenShake.Instance?.Shake(0.18f, 0.35f);

            if (PoolManager.Instance != null)
            {
                switch (size)
                {
                    case BallSize.Large:
                        SplitInto(BallSize.Medium, ASConsts.PoolIdBallMedium);
                        break;
                    case BallSize.Medium:
                        SplitInto(BallSize.Small, ASConsts.PoolIdBallSmall);
                        break;
                    case BallSize.Small:
                        DropCoins();
                        break;
                }

                PoolManager.Instance.Despawn(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void SplitInto(BallSize nextSize, string poolId)
        {
            var pos = transform.position;

            var a = PoolManager.Instance.Spawn<BallController>(poolId, pos, Quaternion.identity);
            var b = PoolManager.Instance.Spawn<BallController>(poolId, pos, Quaternion.identity);

            int childHp = Mathf.Max(1, Mathf.CeilToInt(maxHp * 0.6f));
            a?.RandomizeColorType();
            b?.RandomizeColorType();
            a?.Init(nextSize, childHp, _speedMultiplier * 1.05f);
            b?.Init(nextSize, childHp, _speedMultiplier * 1.05f);

            if (a != null) a.Nudge(new Vector2(-1f, 1f));
            if (b != null) b.Nudge(new Vector2(1f, 1f));
        }

        private void Nudge(Vector2 dir)
        {
            if (rb == null) return;
            rb.AddForce(dir.normalized * splitImpulse, ForceMode2D.Impulse);
        }

        private void DropCoins()
        {
            if (UpgradeManager.Instance == null) return;
            if (PoolManager.Instance == null) return;

            int count = Random.Range(smallCoinDropRange.x, smallCoinDropRange.y + 1);
            for (int i = 0; i < count; i++)
            {
                var c = PoolManager.Instance.Spawn<CoinController>(ASConsts.PoolIdCoin, transform.position, Quaternion.identity);
                c?.Init(value: 1);
            }
        }

        private void ApplyRandomStartVelocity()
        {
            if (rb == null) return;
            float angle = Random.Range(25f, 155f) * Mathf.Deg2Rad;
            float speed = Random.Range(minStartSpeed, maxStartSpeed) * _speedMultiplier;
            rb.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        }

        public void OnSpawned()
        {
            hp = Mathf.Max(1, maxHp);
            _speedMultiplier = 1f;
            UpdateHpDisplay();
            if (rb != null) rb.velocity = Vector2.zero;
            ApplyColorSprite();
        }

        public void OnDespawned()
        {
            if (rb != null) rb.velocity = Vector2.zero;
        }

        private void UpdateHpDisplay()
        {
            if (hpDisplay != null)
            {
                hpDisplay.text = $"{hp}/{maxHp}";
            }
        }

        public void RandomizeColorType()
        {
            colorType = (BallColorType)Random.Range(0, 3);
            ApplyColorSprite();
        }

        public void SetColorType(BallColorType type)
        {
            colorType = type;
            ApplyColorSprite();
        }

        private void ApplyColorSprite()
        {
            if (spriteRenderer == null) return;
            Sprite s = null;
            switch (colorType)
            {
                case BallColorType.Red:
                    s = redSprite;
                    break;
                case BallColorType.Blue:
                    s = blueSprite;
                    break;
                case BallColorType.Green:
                    s = greenSprite;
                    break;
            }

            if (s != null) spriteRenderer.sprite = s;
        }
    }
}

