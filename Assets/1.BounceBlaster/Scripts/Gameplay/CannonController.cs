using UnityEngine;

namespace ArcadeSurvival
{
    [DisallowMultipleComponent]
    public sealed class CannonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private float xPadding = 0.5f;
        [SerializeField] private float smoothTime = 0.05f;

        [Header("Shooting")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private float bulletSpeed = 18f;

        private bool _enabledGameplay;
        private float _targetX;
        private float _xVel;
        private float _fireTimer;

        private void Awake()
        {
            if (gameplayCamera == null) gameplayCamera = Camera.main;
            _targetX = transform.position.x;
        }

        private void OnEnable()
        {
            _fireTimer = 0f;
        }

        public void EnableGameplay(bool enabled)
        {
            _enabledGameplay = enabled;
            _fireTimer = 0f;
        }

        private void Update()
        {
            if (!_enabledGameplay) return;

            UpdateInputTargetX();
            UpdateMovement();
            UpdateAutoFire();
        }

        private void UpdateInputTargetX()
        {
            if (Input.GetMouseButton(0))
            {
                var wp = gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
                _targetX = wp.x;
            }
            else if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    var wp = gameplayCamera.ScreenToWorldPoint(t.position);
                    _targetX = wp.x;
                }
            }
        }

        private void UpdateMovement()
        {
            float clamped = ScreenBounds2D.ClampX(gameplayCamera, _targetX, xPadding, zPlane: 0f);
            var pos = transform.position;
            float newX = Mathf.SmoothDamp(pos.x, clamped, ref _xVel, smoothTime);
            transform.position = new Vector3(newX, pos.y, pos.z);
        }

        public float interval;
        public bool tet;

        private void UpdateAutoFire()
        {
            if (UpgradeManager.Instance == null || PoolManager.Instance == null) return;
            if (muzzle == null) return;

            if (!tet)
                interval = UpgradeManager.Instance.Model.CurrentFireInterval;

            _fireTimer += Time.deltaTime;
            if (_fireTimer < interval) return;
            _fireTimer -= interval;

            var bullet = PoolManager.Instance.Spawn<BulletController>(
                ASConsts.PoolIdBullet,
                muzzle.position,
                Quaternion.identity
            );

            if (bullet != null)
            {
                bullet.Fire(
                    damage: UpgradeManager.Instance.Model.CurrentDamage,
                    velocity: Vector2.up * bulletSpeed
                );
            }
        }
    }
}

