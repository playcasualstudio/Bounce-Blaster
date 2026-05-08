using System.Collections;
using UnityEngine;

namespace ArcadeSurvival
{
    [DisallowMultipleComponent]
    public sealed class CannonHitbox : MonoBehaviour
    {
        private bool _gameOverTriggered;
        private bool _isInvincible;
        private Coroutine _invincibilityRoutine;

        public void ResetGameOverFlag()
        {
            _gameOverTriggered = false;
        }

        public void ActivateInvincibility(float duration)
        {
            _isInvincible = true;
            if (_invincibilityRoutine != null)
                StopCoroutine(_invincibilityRoutine);

            _invincibilityRoutine = StartCoroutine(InvincibilityTimer(duration));
        }

        private IEnumerator InvincibilityTimer(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            _isInvincible = false;
            _invincibilityRoutine = null;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_gameOverTriggered) return;
            if (_isInvincible) return;
            if (ASGameManager.Instance == null) return;
            if (ASGameManager.Instance.State != ASRuntimeState.Playing) return;

            if (collision.collider.TryGetComponent<BallController>(out _))
            {
                _gameOverTriggered = true;
                ASGameManager.Instance.TriggerGameOver();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_gameOverTriggered) return;
            if (_isInvincible) return;
            if (ASGameManager.Instance == null) return;
            if (ASGameManager.Instance.State != ASRuntimeState.Playing) return;

            if (other.TryGetComponent<BallController>(out _))
            {
                _gameOverTriggered = true;
                ASGameManager.Instance.TriggerGameOver();
            }
        }
    }
}

