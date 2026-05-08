using UnityEngine;

namespace ArcadeSurvival
{
    [DisallowMultipleComponent]
    public sealed class ScreenShake : MonoBehaviour
    {
        public static ScreenShake Instance { get; private set; }

        [SerializeField] private float frequency = 25f;

        private float _timeLeft;
        private float _amplitude;
        private Vector3 _basePos;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _basePos = transform.localPosition;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Shake(float duration, float amplitude)
        {
            _timeLeft = Mathf.Max(_timeLeft, duration);
            _amplitude = Mathf.Max(_amplitude, amplitude);
        }

        private void LateUpdate()
        {
            if (_timeLeft <= 0f)
            {
                transform.localPosition = _basePos;
                _amplitude = 0f;
                return;
            }

            _timeLeft -= Time.deltaTime;
            float t = Time.time * frequency;
            float x = (Mathf.PerlinNoise(t, 0.1f) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(0.1f, t) - 0.5f) * 2f;

            transform.localPosition = _basePos + new Vector3(x, y, 0f) * _amplitude;

            // Ease out
            _amplitude = Mathf.MoveTowards(_amplitude, 0f, Time.deltaTime * 2.0f);
        }
    }
}

