using UnityEngine;

namespace ArcadeSurvival
{
    public static class ScreenBounds2D
    {
        public static Bounds GetWorldBounds(Camera cam, float zPlane = 0f)
        {
            if (cam == null) cam = Camera.main;
            var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, zPlane));

            Vector3 ViewportToWorld(float vx, float vy)
            {
                var ray = cam.ViewportPointToRay(new Vector3(vx, vy, 0f));
                if (plane.Raycast(ray, out float dist))
                    return ray.GetPoint(dist);
                return cam.transform.position;
            }

            var bl = ViewportToWorld(0f, 0f);
            var tr = ViewportToWorld(1f, 1f);

            var center = (bl + tr) * 0.5f;
            var size = new Vector3(Mathf.Abs(tr.x - bl.x), Mathf.Abs(tr.y - bl.y), 0.01f);
            return new Bounds(center, size);
        }

        public static float ClampX(Camera cam, float x, float padding = 0f, float zPlane = 0f)
        {
            var b = GetWorldBounds(cam, zPlane);
            return Mathf.Clamp(x, b.min.x + padding, b.max.x - padding);
        }
    }
}

