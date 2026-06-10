using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Diagnostics;
using System.Globalization;

namespace Template
{
    class MyApplication
    {
        // member variables
        public Surface screen;
        private Raytracer raytracer;
        private readonly Stopwatch timer = new();

        // constructor
        public MyApplication(Surface screen)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            this.screen = screen;
        }

        // initialize
        public void Init()
        {
            raytracer = new Raytracer(screen);
        }

        // tick: renders one frame
        private TimeSpan deltaTime = new();
        private uint frames = 0;
        private string timeString = "---- ms/frame";

        public void Tick()
        {
            timer.Restart();

            screen.Clear(0);
            raytracer.Render();

            deltaTime += timer.Elapsed;
            frames++;
            if (deltaTime.TotalSeconds > 1)
            {
                timeString = (deltaTime.TotalMilliseconds / frames).ToString("F1") + " ms/frame";
                frames = 0;
                deltaTime = TimeSpan.Zero;
            }

            screen.PrintOutlined(timeString, 2, 2, Color4.White);
        }
       // input handling for camera movement and the FOV adjustment.
        public void HandleInput(KeyboardState keyboard, Vector2 mouseDelta, float scrollDelta)
        {
            Camera cam = raytracer.camera;

            float moveSpeed = 0.1f;     // units per frame
            float mouseSens = 0.1f;     // degrees per pixel of mouse movement
            float fovSpeed = 2f;        // degrees per scroll notch

            // Mouse look: yaw from horizontal movement, pitch from vertical.
            if (mouseDelta.LengthSquared > 0f)
                cam.AddLookAngles(mouseDelta.X * mouseSens, -mouseDelta.Y * mouseSens);

            // All movement directions are relative to the camera orientation so
            // the controls work the same regardless of where you're looking.
            if (keyboard[Keys.W]) cam.Move(new Vector3(0, 0, moveSpeed));
            if (keyboard[Keys.S]) cam.Move(new Vector3(0, 0, -moveSpeed));
            if (keyboard[Keys.A]) cam.Move(new Vector3(moveSpeed, 0, 0));
            if (keyboard[Keys.D]) cam.Move(new Vector3(-moveSpeed, 0, 0));
            if (keyboard[Keys.Space]) cam.Move(new Vector3(0, moveSpeed, 0));
            if (keyboard[Keys.LeftShift]) cam.Move(new Vector3(0, -moveSpeed, 0));

            // Mouse scroll adjusts the FOV
            if (scrollDelta != 0f)
                cam.AdjustFov(-scrollDelta * fovSpeed);
        }
    }
}