using OpenTK.Mathematics;
using System.Threading.Tasks;

namespace Template
{
    // The Raytracer owns the scene, the camera and the display surface.
    // It renders the 3D image on the left half of the screen and the
    // debug view on the right half. This step only sets everything up and
    // clears the two halves. Actual rendering follows in later steps.
    public class Raytracer
    {
        public Scene3D scene;
        public Camera camera;
        public Surface screen;

        // The screen is split into two square halves.
        public int halfWidth;
        public DebugView debug;
        public Color3 ambientLight = new Color3(0.05f, 0.05f, 0.05f);

        public Raytracer(Surface screen)
        {
            this.screen = screen;
            halfWidth = screen.width / 2; // 512 is half of 1024, so the render half is 512x512 pixels.
            debug = new DebugView(screen, halfWidth, screen.height);
            // this part is just setting up the scene and camera.
            scene = new Scene3D();

            // Floor plane with a checkerboard texture.
            scene.primitives.Add(new Plane(new Vector3(0, 1, 0), -1f,
                Material.Checkerboard(
                    new Color3(0.9f, 0.9f, 0.9f),   // light squares
                    new Color3(0.1f, 0.1f, 0.1f),   // dark squares
                    1f)));                          // 1 world unit per square.

            // Three glossy spheres with different shininess exponents
            // so the highlight gets sharper from left to right.
            scene.primitives.Add(new Sphere(new Vector3(-2.5f, 0, 5), 1f,
                new Material(new Color3(1f, 0.2f, 0.2f),
                             new Color3(0.5f, 0.5f, 0.5f), 20f)));    //red
            scene.primitives.Add(new Sphere(new Vector3(0f, 0, 5), 1f,
                           Material.Mirror(new Color3(0.9f, 0.9f, 0.9f))));      //mirror
            scene.primitives.Add(new Sphere(new Vector3(2.5f, 0, 5), 1f,
                new Material(new Color3(0.2f, 0.2f, 1f),
                             new Color3(0.5f, 0.5f, 0.5f), 300f)));   //blue

            // Two point lights with different positions and colors.
            scene.lights.Add(new Light(new Vector3(-3, 5, 2),
                new Color3(12f, 12f, 12f)));
            scene.lights.Add(new Light(new Vector3(4, 4, 1),
                new Color3(8f, 6f, 4f)));

            // Camera at the origin, looking down +z, up is +y.
            // The render half is square so aspect ratio is 1.
            camera = new Camera(
                position: new Vector3(0, 0, 0),
                target: new Vector3(0, 0, 1),
                up: new Vector3(0, 1, 0),
                fov: 90f,
                aspectRatio: 1f);
        }

        // Renders one frame with the 3D view and the debug view.
        public void Render()
        {
            // The debug half with black background
            for (int y = 0; y < screen.height; y++)
                for (int x = halfWidth; x < screen.width; x++)
                    screen.Plot(x, y, new Color3(0.05f, 0.05f, 0.08f));

            // Both views are square, we changed this from the original template.
            int renderSize = halfWidth;          // 512 pixels
            int debugRow = screen.height / 2;    // middle row

            // Render the left half in parallel: one ray per pixel, each row on its own thread.
            Parallel.For(0, screen.height, y =>
            {
                for (int x = 0; x < renderSize; x++)
                {
                    Ray ray = camera.GetPrimaryRay(x, y, renderSize, screen.height);
                    Color3 color = Trace(ray, 0);
                    screen.Plot(x, y, color);
                }
            });

            // Draw the debug view on top of the right half.
            DrawDebug();

            // Draw every Nth primary ray of the middle row and also a shadow ray to each light at the hit point
            const int N = 10;
            const float epsilon = 0.0001f;
            for (int x = 0; x < renderSize; x += N)
            {
                Ray ray = camera.GetPrimaryRay(x, debugRow, renderSize, screen.height);
                Intersection hit = scene.Intersect(ray);

                float length = (hit != null) ? hit.distance : 12f;
                Vector3 end = ray.E + length * ray.D;

                debug.Line(ray.E.X, ray.E.Z, end.X, end.Z,
                    new Color3(1f, 0f, 0f));   // red primary rays

                if (hit != null)
                {
                    if (hit.primitive.material.isMirror)
                    {
                        // A pure mirror doesn't get shadow rays, so draw the reflected ray instead
                        Vector3 Rdir = ray.D - 2f * Vector3.Dot(ray.D, hit.normal) * hit.normal;

                        // Follow the reflected ray to its next hit.
                        Ray reflectedRay = new Ray(hit.point + Rdir * epsilon, Rdir);
                        Intersection reflHit = scene.Intersect(reflectedRay);
                        float reflLen = (reflHit != null) ? reflHit.distance : 12f;
                        Vector3 reflEnd = reflectedRay.E + reflLen * reflectedRay.D;

                        debug.Line(hit.point.X, hit.point.Z,
                                   reflEnd.X, reflEnd.Z,
                                   new Color3(1f, 1f, 0f));   // yellow reflected rays
                    }
                    else
                    {
                        // For a normal surface we draw a shadow ray to each light.
                        foreach (Light light in scene.lights)
                        {
                            Vector3 toLight = light.location - hit.point;
                            float dist = toLight.Length;
                            Vector3 L = toLight / dist;

                            Ray shadowRay = new Ray(hit.point + hit.normal * epsilon, L);
                            bool occluded = scene.IsOccluded(shadowRay, dist);

                            Color3 shadowColor = occluded
                                ? new Color3(0.4f, 0.4f, 0.4f)   // blocked
                                : new Color3(0f, 1f, 0f);        // lit

                            debug.Line(hit.point.X, hit.point.Z,
                                       light.location.X, light.location.Z,
                                       shadowColor);
                        }
                    }
                }
            }

            // White boundary line between the two views
            for (int y = 0; y < screen.height; y++)
                screen.Plot(halfWidth, y, new Color3(1f, 1f, 1f));
        }

        // Draw the scene from the top.
        void DrawDebug()
        {
            // Spheres as circles.
            foreach (Primitive p in scene.primitives)
            {
                if (p is Sphere s)
                    debug.Circle(s.center.X, s.center.Z, s.radius, s.color);
            }

            // The screen plane.
            debug.Line(camera.p0.X, camera.p0.Z, camera.p1.X, camera.p1.Z,
                new Color3(0.6f, 0.6f, 0.6f));

            // The camera position as a yellow dot.
            debug.Dot(camera.position.X, camera.position.Z,
                new Color3(1f, 1f, 0f));
        }

        public int maxRecursionDepth = 5;   // adjustable cap on mirror bounces

        // Trace a ray into the scene and return the color it sees.
        Color3 Trace(Ray ray, int depth)
        {
            Intersection hit = scene.Intersect(ray);
            if (hit == null) return new Color3(0f, 0f, 0f);   // background

            Material mat = hit.primitive.material;

            // When it hits a mirror surface, we need to trace a reflected ray to see what it sees. The color of the mirror is the color of the reflected ray multiplied by the mirror color.
            if (mat.isMirror)
            {
                if (depth >= maxRecursionDepth)
                    return new Color3(0f, 0f, 0f);   // bounce limit reached so we just see black in the mirror

                // Reflect the ray direction around the normal with R = V - 2(V.N)N
                Vector3 R = ray.D - 2f * Vector3.Dot(ray.D, hit.normal) * hit.normal;

                // Offset the start point so you avoid shadow acne because of the slef intersection.
                const float epsilon = 0.0001f;
                Ray reflectedRay = new Ray(hit.point + R * epsilon, R);

                // We see what the reflected ray sees
                return mat.mirrorColor * Trace(reflectedRay, depth + 1);
            }

            return Shade(hit, -ray.D); 
        }

        // Phong shading at the hit point, summing contributions from all lights.
        Color3 Shade(Intersection hit, Vector3 viewDir)
        {
            Material mat = hit.primitive.material;

            // Pick the diffuse color. For a checkerboard plane, look it up from (u,v)
            // checker = ((int)u + (int)v) & 1
            Color3 kd = mat.diffuse;
            if (mat.hasCheckerboard && hit.primitive is Plane plane)
            {
                var (u, v) = plane.TexCoords(hit.point);
                u /= mat.checkerScale;
                v /= mat.checkerScale;
                int cu = (int)MathF.Floor(u);
                int cv = (int)MathF.Floor(v);
                bool even = (((cu + cv) % 2) + 2) % 2 == 0;   // robust for negatives
                kd = even ? mat.checkerColor1 : mat.checkerColor2;
            }

            // Start with the ambient term k_a * L_a
            Color3 result = mat.ambient * ambientLight;

            foreach (Light light in scene.lights)
            {
                Vector3 toLight = light.location - hit.point;
                float dist = toLight.Length;
                Vector3 L = toLight / dist;          // normalized light direction

                float nDotL = Vector3.Dot(hit.normal, L);
                if (nDotL <= 0f) continue;           // light hits the back side

                // Shadow ray: skip this light if it's blocked. Epsilon avoids acne.
                const float epsilon = 0.0001f;
                Ray shadowRay = new Ray(hit.point + hit.normal * epsilon, L);
                if (scene.IsOccluded(shadowRay, dist)) continue;

                float attenuation = 1f / (dist * dist);

                Color3 diffuse = kd * nDotL;

                // Specular term: k_s * max(0, V.R)^n. R is L reflected about N
                // our L points toward the light, so R = 2(N.L)N - L
                Vector3 R = Vector3.Normalize(2f * nDotL * hit.normal - L);
                float vDotR = Vector3.Dot(viewDir, R);
                Color3 specular = new Color3(0f, 0f, 0f);
                if (vDotR > 0f)
                {
                    float spec = MathF.Pow(vDotR, mat.shininess);
                    specular = mat.specular * spec;
                }

                // Combined contribution from this light
                result += light.intensity * ((diffuse + specular) * attenuation);
            }

            return result;
        }
    }
}