using UnityEngine;

namespace ArcadeSurvival
{
    public sealed class BoundsWallBuilder2D : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private float thickness = 1.0f;
        [SerializeField] private float zPlane = 0f;
        [SerializeField] private bool includeFloor = true;

        [Header("Physics")]
        [SerializeField] private PhysicsMaterial2D bounceMaterial;

        private void Awake()
        {
            if (gameplayCamera == null) gameplayCamera = Camera.main;
        }

        private void Start()
        {
            BuildOrRebuild();
        }

        public void BuildOrRebuild()
        {
            foreach (Transform child in transform)
                Destroy(child.gameObject);

            var b = ScreenBounds2D.GetWorldBounds(gameplayCamera, zPlane);

            CreateWall("Wall_Left",
                center: new Vector2(b.min.x - thickness * 0.5f, b.center.y),
                size: new Vector2(thickness, b.size.y + thickness * 2f));

            CreateWall("Wall_Right",
                center: new Vector2(b.max.x + thickness * 0.5f, b.center.y),
                size: new Vector2(thickness, b.size.y + thickness * 2f));

            CreateWall("Wall_Top",
                center: new Vector2(b.center.x, b.max.y + thickness * 0.5f),
                size: new Vector2(b.size.x + thickness * 2f, thickness));

            if (includeFloor)
            {
                CreateWall("Wall_Floor",
                    center: new Vector2(b.center.x, b.min.y - thickness * 0.5f),
                    size: new Vector2(b.size.x + thickness * 2f, thickness));
            }
        }

        private void CreateWall(string name, Vector2 center, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = new Vector3(center.x, center.y, 0f);

            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
            if (bounceMaterial != null)
                col.sharedMaterial = bounceMaterial;
        }

        private void OnDrawGizmos()
        {
            if (gameplayCamera == null)
                gameplayCamera = Camera.main;

            if (gameplayCamera == null)
                return;

            var b = ScreenBounds2D.GetWorldBounds(gameplayCamera, zPlane);

            // Draw walls with semi-transparent blue
            Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.3f);

            // Left wall
            DrawWallGizmo(new Vector2(b.min.x - thickness * 0.5f, b.center.y),
                new Vector2(thickness, b.size.y + thickness * 2f));

            // Right wall
            DrawWallGizmo(new Vector2(b.max.x + thickness * 0.5f, b.center.y),
                new Vector2(thickness, b.size.y + thickness * 2f));

            // Top wall
            DrawWallGizmo(new Vector2(b.center.x, b.max.y + thickness * 0.5f),
                new Vector2(b.size.x + thickness * 2f, thickness));

            // Floor wall
            if (includeFloor)
            {
                DrawWallGizmo(new Vector2(b.center.x, b.min.y - thickness * 0.5f),
                    new Vector2(b.size.x + thickness * 2f, thickness));
            }
        }

        private void DrawWallGizmo(Vector2 center, Vector2 size)
        {
            var pos = new Vector3(center.x, center.y, zPlane);
            var scale = new Vector3(size.x, size.y, 0.1f);
            Gizmos.DrawCube(pos, scale);
        }
    }
}

