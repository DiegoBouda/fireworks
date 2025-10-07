using System.Runtime.Intrinsics.X86;

namespace ShapeLibrary
{
    internal class Circle : ICircle
    {
        public float Radius { get; }
        public Vector Center { get; }
        public List<Vector> Vertices { get; }
        public Colour Colour { get; }

        public Circle(float x, float y, float radius, Colour colour)
        {
            if (radius <= 0)
                throw new ArgumentException("Radius must be greater than zero.", nameof(radius));

            Center = new Vector(x, y);
            Radius = radius;
            Colour = colour;

            Vertices = new List<Vector>();
            int points = 200;
            for (int i = 0; i < points; i++)
            {
                float q = 2.0f * MathF.PI * i / points;
                float vx = Center.X + Radius * MathF.Cos(q);
                float vy = Center.Y + Radius * MathF.Sin(q);
                Vertices.Add(new Vector(vx, vy));
            }
        }
    }
   
}