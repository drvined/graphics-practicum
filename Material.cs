using OpenTK.Mathematics;

namespace Template
{
    public class Material
    {
        public Color3 diffuse;     // k_d : base color (RGB, in [0,1])
        public Color3 specular;    // k_s : highlight color (RGB)
        public float shininess;    // n   : specular exponent (glossiness)
        public Color3 ambient;     // k_a : ambient color (usually equal to k_d)

        public bool isMirror;      // pure specular (mirror) surface?
        public Color3 mirrorColor; // k_m : mirror reflection color (white = perfect)
        public bool hasCheckerboard;  // procedural checkerboard texture?
        public Color3 checkerColor1;  // first checker color
        public Color3 checkerColor2;  // second checker color
        public float checkerScale;    // size of the checker squares (world units)

        // A regular diffuse/glossy material.
        public Material(Color3 diffuse, Color3 specular, float shininess)
        {
            this.diffuse = diffuse;
            this.specular = specular;
            this.shininess = shininess;
            this.ambient = diffuse;     // k_a typically equals k_d
            this.isMirror = false;
            this.mirrorColor = new Color3(0f, 0f, 0f);
        }

        // Convenience: a purely diffuse material (no specular highlight).
        public static Material Diffuse(Color3 color)
        {
            return new Material(color, new Color3(0f, 0f, 0f), 1f);
        }

        // Convenience: a pure mirror material.
        public static Material Mirror(Color3 reflectionColor)
        {
            Material m = new Material(new Color3(0f, 0f, 0f),
                                      new Color3(0f, 0f, 0f), 1f);
            m.isMirror = true;
            m.mirrorColor = reflectionColor;
            return m;

        }
        // A diffuse material with a procedural checkerboard pattern.
        public static Material Checkerboard(Color3 c1, Color3 c2, float scale)
        {
            Material m = new Material(c1, new Color3(0f, 0f, 0f), 1f);
            m.hasCheckerboard = true;
            m.checkerColor1 = c1;
            m.checkerColor2 = c2;
            m.checkerScale = scale;
            return m;
        }
    }
}