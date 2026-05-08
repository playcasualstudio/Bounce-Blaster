using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class ASSceneRefs : MonoBehaviour
    {
        public static Transform CannonTransform { get; private set; }
        public static Collider2D CannonCollider { get; private set; }

        [Header("Assign in scene")]
        [SerializeField] private CannonController cannon;
        [SerializeField] private Collider2D cannonCollider;

        private void Awake()
        {
            if (cannon != null) CannonTransform = cannon.transform;
            if (cannonCollider != null) CannonCollider = cannonCollider;
        }

        private void OnDestroy()
        {
            if (CannonTransform == (cannon != null ? cannon.transform : null)) CannonTransform = null;
            if (CannonCollider == cannonCollider) CannonCollider = null;
        }
    }
}

