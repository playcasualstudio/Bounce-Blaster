using UnityEngine;

namespace ArcadeSurvival
{
    [DisallowMultipleComponent]
    public sealed class HitFxController : MonoBehaviour, IPoolable
    {
        [SerializeField] private float life = 0.25f;
        [SerializeField] private SpriteRenderer sr;
        [SerializeField] private float startAlpha = 0.85f;

        private float _t;

        private void Reset()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            _t += Time.deltaTime;
            float a = Mathf.Clamp01(1f - (_t / Mathf.Max(0.001f, life)));
            if (sr != null)
            {
                var c = sr.color;
                c.a = a * startAlpha;
                sr.color = c;
            }

            if (_t >= life)
                Despawn();
        }

        public void OnSpawned()
        {
            _t = 0f;
            if (sr != null)
            {
                var c = sr.color;
                c.a = startAlpha;
                sr.color = c;
            }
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

