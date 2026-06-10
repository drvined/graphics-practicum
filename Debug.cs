using OpenTK.Mathematics;

namespace Template
{
    // The debug view looked at from above. On the right side of the screen.
    public class DebugView
    {
        readonly Surface screen;
        readonly int offsetX;   // Left border
        readonly int size;

        // The coordinates of the debug view
        const float xMin = -6f, xMax = 6f;
        const float zMin = -1f, zMax = 11f;

        public DebugView(Surface screen, int offsetX, int size)
        {
            this.screen = screen;
            this.offsetX = offsetX;
            this.size = size;
        }

        //changes world coordinates to screen pixels in the debug view.

        public (int px, int py) WorldToScreen(float worldX, float worldZ)
        {
            float u = (worldX - xMin) / (xMax - xMin);
            float v = (worldZ - zMin) / (zMax - zMin);

            int px = offsetX + (int)(u * size);
            int py = (int)((1f - v) * size);  
           // Flip it because if something is far away in the world, the z is large
           // but it's on row 0 in the debug view.
            return (px, py);
        }

        public void Dot(float worldX, float worldZ, Color3 c) // Makes the camera dot bigger
        {
            var (px, py) = WorldToScreen(worldX, worldZ);
            screen.Plot(px, py, c);
            screen.Plot(px + 1, py, c);
            screen.Plot(px, py + 1, c);
            screen.Plot(px + 1, py + 1, c);
        }


        public void Line(float x1, float z1, float x2, float z2, Color3 c)
        {
            var (px1, py1) = WorldToScreen(x1, z1);
            var (px2, py2) = WorldToScreen(x2, z2);
            ClipToLeftEdge(ref px1, ref py1, ref px2, ref py2);
            screen.Line(px1, py1, px2, py2, c);
        }

        // Clip a line segment against the left edge of the debug half (x = offsetX),
        // keeping the part with x >= offsetX. Both endpoints are adjusted as needed.
        void ClipToLeftEdge(ref int x1, ref int y1, ref int x2, ref int y2)
        {
            bool in1 = x1 >= offsetX;
            bool in2 = x2 >= offsetX;

            if (in1 && in2) return;          // fully inside, nothing to do
            if (!in1 && !in2)                // fully outside: collapse to the edge
            {
                x1 = x2 = offsetX;
                return;
            }

            // One endpoint is outside: move it onto the edge, interpolating y.
            // Guard against a zero horizontal span to avoid divide-by-zero.
            if (x2 != x1)
            {
                float tEdge = (offsetX - x1) / (float)(x2 - x1);
                int yEdge = (int)(y1 + tEdge * (y2 - y1));
                if (!in1) { x1 = offsetX; y1 = yEdge; }
                else { x2 = offsetX; y2 = yEdge; }
            }
            else
            {
                if (!in1) x1 = offsetX;
                else x2 = offsetX;
            }
        }

        // Draw a circle (a sphere seen from above) as ~100 short line segments.
        public void Circle(float centerX, float centerZ, float radius, Color3 c)
        {
            const int segments = 100;
            float prevX = centerX + radius;
            float prevZ = centerZ;
            for (int i = 1; i <= segments; i++)
            {
                float angle = (float)(i / (float)segments * 2.0 * System.Math.PI);
                float curX = centerX + radius * MathF.Cos(angle);
                float curZ = centerZ + radius * MathF.Sin(angle);
                Line(prevX, prevZ, curX, curZ, c);
                prevX = curX;
                prevZ = curZ;
            }
        }
    }
}