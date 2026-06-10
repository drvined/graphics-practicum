using OpenTK.Mathematics;

namespace Template
{
    // Stores the result of a ray/primitive intersection.
    public class Intersection
    {
        public float distance;      // t-value where the hit occurred
        public Primitive primitive; // which primitive was hit
        public Vector3 normal;      // surface normal at the hit point
        public Vector3 point;       // world-space position of the hit

        public Intersection(float distance, Primitive primitive, Vector3 normal, Vector3 point)
        {
            this.distance = distance;
            this.primitive = primitive;
            this.normal = normal;
            this.point = point;
        }
    }
}