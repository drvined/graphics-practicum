using System.Drawing;
using System.Numerics;
using System.Reflection;
using SixLabors.ImageSharp.Processing;

namespace Template
{
    public class Camera
    {
        private Vector3 position, la_direction, up_direction;

        private void camera() //should be able to update if you input arrows - probleem voor later
        {
            position = new Vector3(0,0,0);
            la_direction = new Vector3(0,0,1); //Z - its looking forward
            up_direction = new Vector3(0,1,0); //Y up
        }

        public Camera(Vector3 pos, Vector3 la, Vector3 up
        {
            pos = position;
            la = la_direction;
            up = up_direction;

        }
        
        void ScreenPlane()
        {
            float planeHeight = 10;
            float planeWidth = 20;
            Vector3 blLocal = new Vector3(-1, -1, 3);

            DrawPoint(Point);
        }
    
    //draw the plane

    }

}