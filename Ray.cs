using OpenTK.Mathematics;

namespace Template
{
    // A ray is an infinite half-line: p(t) = E + t * D, with t > 0.
    public class Ray
    {
        public Vector3 E;        // origin
        public Vector3 D;        // direction (kept normalized)
        public float t;          // distance to the nearest intersection so far

        public Ray(Vector3 origin, Vector3 direction)
        {
            E = origin;
            D = Vector3.Normalize(direction);
            t = float.MaxValue;  // no intersection found yet
        }

        // The point along the ray at the current intersection distance.
        public Vector3 IntersectionPoint => E + t * D;
    }
}