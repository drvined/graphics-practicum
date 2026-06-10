using OpenTK.Mathematics;

namespace Template
{
    // Base class for everything a ray can hit.
    // For now a primitive also carries a simple color; materials come later.
    public abstract class Primitive
    {
        public Color3 color;
        public Material material;

        // Returns the nearest positive intersection of the ray with this primitive,
        // or null if there is none. Implementations also update ray.t when they find
        // a closer hit, so the caller can keep track of the closest one overall.
        public abstract Intersection Intersect(Ray ray);
    }

    // A sphere defined by a center position and a radius.
    public class Sphere : Primitive
    {
        public Vector3 center;
        public float radius;

        public Sphere(Vector3 center, float radius, Material material)
        {
            this.center = center;
            this.radius = radius;
            this.material = material;
            this.color = material.diffuse;   // use diffuse color for the debug circle
        }

        public override Intersection Intersect(Ray ray)
        {
            // Vector from the ray origin to the sphere center.
            Vector3 c = center - ray.E;

            // t-value of the point on the ray closest to the sphere center
            // (projection of c onto the ray direction; D is normalized).
            float tca = Vector3.Dot(c, ray.D);

            // Squared distance from the sphere center to that closest point.
            // (We avoid a sqrt here by comparing squared lengths.)
            float d2 = Vector3.Dot(c, c) - tca * tca;
            float r2 = radius * radius;

            // If the closest approach is farther than the radius, the ray misses.
            if (d2 > r2) return null;

            // Half-chord length: how far from the closest point the
            // ray enters/exits the sphere (Pythagoras).
            float thc = MathF.Sqrt(r2 - d2);

            // Entry and exit distances along the ray.
            float t0 = tca - thc;   // near hit
            float t1 = tca + thc;   // far hit

            // Pick the nearest hit that is in front of the ray origin.
            // If t0 < 0 the origin is inside (or past) the sphere, so use t1.
            float tHit = t0;
            if (tHit < 0) tHit = t1;
            if (tHit < 0) return null;   // sphere is entirely behind the ray

            // Only report this hit if it is closer than anything found so far.
            if (tHit > ray.t) return null;
            ray.t = tHit;

            Vector3 hitPoint = ray.E + tHit * ray.D;
            Vector3 normal = Vector3.Normalize(hitPoint - center);
            return new Intersection(tHit, this, normal, hitPoint);
        }
    }


    public class Plane : Primitive
    {
        public Vector3 normal;
        public float distance;   // signed distance from the origin along the normal
        public Vector3 uAxis;    // in-plane basis vector for the u texture coordinate
        public Vector3 vAxis;    // in-plane basis vector for the v texture coordinate
        public Plane(Vector3 normal, float distance, Material material)
        {
            this.normal = Vector3.Normalize(normal);
            this.distance = distance;
            this.material = material;
            this.color = material.diffuse;

            // Build two orthonormal vectors that lie in the plane, so we can
            // express any point on the plane as O + u*uAxis + v*vAxis and use
            // (u, v) as texture coordinates (see texture mapping notes).
            // Pick a helper axis that isn't parallel to the normal.
            Vector3 helper = MathF.Abs(this.normal.Y) < 0.99f
                ? new Vector3(0, 1, 0)
                : new Vector3(1, 0, 0);
            uAxis = Vector3.Normalize(Vector3.Cross(helper, this.normal));
            vAxis = Vector3.Cross(this.normal, uAxis);
        }

        // Texture coordinates of a point on the plane, in world units.
        public (float u, float v) TexCoords(Vector3 p)
        {
            return (Vector3.Dot(p, uAxis), Vector3.Dot(p, vAxis));
        }

        public override Intersection Intersect(Ray ray)
        {
            float denom = Vector3.Dot(ray.D, normal);

            // If the ray is (nearly) parallel to the plane, there is no usable hit.
            if (MathF.Abs(denom) < 1e-6f) return null;

            // Solve (E + t*D) . n = distance  ->  t = (distance - E.n) / (D.n)
            float tHit = (distance - Vector3.Dot(ray.E, normal)) / denom;
            if (tHit < 0) return null;          // plane is behind the ray
            if (tHit > ray.t) return null;      // something closer was already hit
            ray.t = tHit;

            Vector3 hitPoint = ray.E + tHit * ray.D;
            return new Intersection(tHit, this, normal, hitPoint);
        }
    }
}