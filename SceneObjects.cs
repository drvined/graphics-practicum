using OpenTK.Mathematics;
using System.Collections.Generic;

namespace Template
{
    // A point light with a location and an RGB intensity.
    // Intensity can exceed 1 (light, not material), per the assignment's color rules.
    public class Light
    {
        public Vector3 location;
        public Color3 intensity;

        public Light(Vector3 location, Color3 intensity)
        {
            this.location = location;
            this.intensity = intensity;
        }
    }

    // The camera
    public class Camera
    {
        public Vector3 position;   // E
        public Vector3 viewDir;    // V (normalized)
        public Vector3 upDir;      // U (normalized)
        public Vector3 rightDir;   // R (normalized)

        // Screen plane corners.
        public Vector3 p0;  // top-left
        public Vector3 p1;  // top-right
        public Vector3 p2;  // bottom-left

        public float fov;          // field of view in degrees
        public float aspectRatio;  // width / height
        public float yaw;          // horizontal look angle in degrees
        public float pitch;        // vertical look angle in degrees

        public Camera(Vector3 position, Vector3 target, Vector3 up, float fov, float aspectRatio)
        {
            this.position = position;
            this.fov = fov;
            this.aspectRatio = aspectRatio;
            this.yaw = 0f;      // looking along +z
            this.pitch = 0f;
            SetView(position, target, up);
        }

        // Build an orthonormal basis (V, R, U) that looks from 'position' to 'target'.
        // Screen plane corners are computed from the FOV. Filled in fully in step 4;
        // for now we just establish the basis so the class is usable.
        public void SetView(Vector3 position, Vector3 target, Vector3 up)
        {
            this.position = position;
            viewDir = Vector3.Normalize(target - position);
            rightDir = Vector3.Normalize(Vector3.Cross(viewDir, up));
            upDir = Vector3.Cross(rightDir, viewDir);

            // Distance d from the eye to the screen plane for the given FOV:
            // half-width 1 at distance d means tan(fov/2) = 1/d  ->  d = 1/tan(fov/2).
            float halfFovRad = MathHelper.DegreesToRadians(fov) * 0.5f;
            float d = 1f / MathF.Tan(halfFovRad);

            Vector3 center = position + d * viewDir;       // C = E + d*V
            Vector3 halfRight = rightDir * aspectRatio;    // scale x by aspect ratio
            Vector3 halfUp = upDir;

            p0 = center - halfRight + halfUp;   // top-left
            p1 = center + halfRight + halfUp;   // top-right
            p2 = center - halfRight - halfUp;   // bottom-left
        }
        // Screen plane basis vectors, from the corners
        //   u = p1 - p0  (left to right),  v = p2 - p0  (top to bottom).
        // For pixel (x, y) in a w x h image:  a = x/w,  b = y/h.
        // Point on screen:  p(a,b) = p0 + a*u + b*v.
        // Ray direction:    D = normalize(p(a,b) - E).
        public Ray GetPrimaryRay(int x, int y, int width, int height)
        {
            float a = (x + 0.5f) / width;    // +0.5 to aim at the pixel center
            float b = (y + 0.5f) / height;

            // u normally runs p0 -> p1, but because rightDir points toward
            // world -x for the default camera, that mirrors the image
            // horizontally. Flip u so screen-x increases with world-x,
            // matching the debug view.
            Vector3 u = p0 - p1;
            Vector3 v = p2 - p0;
            Vector3 pointOnScreen = p1 + a * u + b * v;

            return new Ray(position, pointOnScreen - position);
        }
        // Move the camera along its own axes and rebuild the screen plane.
        public void Move(Vector3 delta)
        {
            // delta is (right, up, forward) in camera-local space.
            Vector3 newPos = position
                + rightDir * delta.X
                + upDir * delta.Y
                + viewDir * delta.Z;
            SetView(newPos, newPos + viewDir, upDir);
        }

        // Add to the look angles (used by mouse look) and rebuild the view.
        // Pitch is clamped so you can't flip over the top/bottom.
        public void AddLookAngles(float deltaYaw, float deltaPitch)
        {
            yaw += deltaYaw;
            pitch += deltaPitch;
            pitch = MathHelper.Clamp(pitch, -89f, 89f);
            ApplyLookAngles();
        }

        // Rebuild the view direction from the current yaw/pitch angles.
        void ApplyLookAngles()
        {
            float y = MathHelper.DegreesToRadians(yaw);
            float p = MathHelper.DegreesToRadians(pitch);

            // Forward direction from yaw (around world +y) and pitch.
            Vector3 forward = new Vector3(
                MathF.Sin(y) * MathF.Cos(p),
                MathF.Sin(p),
                MathF.Cos(y) * MathF.Cos(p));

            SetView(position, position + Vector3.Normalize(forward), new Vector3(0, 1, 0));
        }

        // Change the field of view. Clamped to a sensible range.
        public void AdjustFov(float deltaDegrees)
        {
            fov = MathHelper.Clamp(fov + deltaDegrees, 10f, 170f);
            SetView(position, position + viewDir, upDir);
        }
    }

    // The scene owns all primitives and lights and provides intersection queries.
    public class Scene3D
    {
        public List<Primitive> primitives = new List<Primitive>();
        public List<Light> lights = new List<Light>();

        // Returns the closest intersection of the ray with any primitive, or null.
        public Intersection Intersect(Ray ray)
        {
            Intersection closest = null;
            foreach (Primitive p in primitives)
            {
                Intersection hit = p.Intersect(ray);
                if (hit != null) closest = hit;  // Intersect() already updates ray.t
            }
            return closest;
        }

        // Fast occlusion test for shadow rays: is there ANY hit between
        // 0+epsilon and maxDistance-epsilon? We don't care where exactly.
        public bool IsOccluded(Ray ray, float maxDistance)
        {
            const float epsilon = 0.0001f;
            foreach (Primitive p in primitives)
            {
                Ray probe = new Ray(ray.E, ray.D);
                Intersection hit = p.Intersect(probe);
                if (hit != null && hit.distance > epsilon && hit.distance < maxDistance - epsilon)
                    return true;
            }
            return false;
        }
    }
}