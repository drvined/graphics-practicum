Team members:
* 9472711 Matthieu Meylemans
* 1283812 Aidan Wetsteijn
* 2376040 Lyra Kalisvaart 

Tick the boxes below for the implemented features. Add a brief note only if necessary, e.g., if it's only partially working, or how to turn it on.

Formalities:
[X] This readme.txt
[ ] Cleaned (no obj/bin folders)

Minimum requirements implemented:
[X] Camera: position and orientation controls, field of view in degrees
    Controls: If you're familiar with Minecraft, it's almost the same as in creative mode.
      Mouse        - Looking around. press tab to lock the mouse to the window. 
      W/A/S/D - move forward / left / back / right
      Space        - move up
      Left Shift   - move down
      Mouse wheel  - change FOV
      Escape       - quit
  

[X] Primitives: plane, sphere

[X] Lights: at least 2 point lights, additive contribution,
    shadows without "acne"
    (two point lights; shadow rays use an epsilon offset to avoid shadow acne)

[X] Diffuse shading: (N.L), distance attenuation

[X] Phong shading: (R.V), exponent
    (combined diffuse + glossy + ambient term)

[X] Diffuse color texture: procedural checkerboard on the floor plane,
    using (u,v) coordinates derived from an in-plane basis

[X] Mirror reflection: recursive, with an adjustable maximum recursion depth

[X] Debug visualization: sphere primitives, primary rays, shadow rays,
    and reflected (secondary) rays, drawn in a top-down view on the
    right half of the window

Bonus features implemented:
[ ] Triangle primitives: must use the algorithm from the lectures, single triangles or meshes

[ ] Interpolated normals: only required on triangle primitives, 3 different vertex normals must be specified

[ ] Spot lights: smooth falloff optional

[ ] Glossy reflections: not only of light sources but of other objects

[ ] Anti-aliasing

[X] Parallelized
Method: ... parallel-for over the image rows (System.Threading.Tasks.Parallel.For)

[ ] Bump or normal mapping: on all implemented primitives

[ ] Environment mapping: sphere or cube map, without intersecting actual sphere/cube/triangle primitives

[ ] Refraction: also requires a reflected ray at every refractive surface, recursive

[ ] Area lights: soft shadows

[ ] Scene graph: nodes containing transformations, 3D models or primitives, and child nodes; flattening optional

[ ] Acceleration structure: bounding box or hierarchy, scene with 5000+ primitives
Performance comparison: ... (provide one measurement of speed/time with and without the acceleration structure)

[ ] GPU implementation
Method: ... (for example: fragment shader, compute shader, ILGPU, or CUDA)

Notes:
...
Materials and sources used:
- INFOGR course lecture slides.

- "Fundamentals of Computer Graphics" by Steve Marschner and Peter Shirley
  (referenced by the course slides). Especially Chapter 4 and 5 for ray tracing and shading.

- The provided INFOGR C# template (Surface, Color3, OpenTKApp, Util),
  used unmodified except for the window size in template.cs and the
  render call in MyApplication.cs.

-iRobSch Notion page, containing notes and summaries of the lectures, formulas and pseudocode for ray tracing.
