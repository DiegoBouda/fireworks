using System.Runtime.Intrinsics.X86;

namespace ShapeLibrary
{
    internal class Circle : ICircle
    {
        private const int Points = 200;

        // Precomputed unit-circle direction vectors.
        // This avoids calling MathF.Sin/MathF.Cos every time vertices are updated.
        private static readonly Vector[] UnitCircleCache = BuildUnitCircleCache();


        public float Radius { get; }
        public Vector Center { get; private set; }
        public List<Vector> Vertices { get; }
        public Colour Colour { get; }

        public Circle(float x, float y, float radius, Colour colour)
        {
            if (radius <= 0)
                throw new ArgumentException("Radius must be greater than zero.", nameof(radius));

            Center = new Vector(x, y);
            Radius = radius;
            Colour = colour;

            // Preallocate vertices once to avoid per-frame allocations.
            Vertices = new List<Vector>(Points);
            for (int i = 0; i < Points; i++)
                Vertices.Add(new Vector(0, 0)); 

            // Compute final positions once at construction.
            UpdateVertices(); 
        }

        private static Vector[] BuildUnitCircleCache()
        {   
            // Builds a lookup table of normalized direction vectors around a circle.
            // This replaces expensive sin/cos operations during animation.
            var cache = new Vector[Points];

            for (int i = 0; i < Points; i++)
            {
                float angle = 2.0f * MathF.PI * i / Points;
                cache[i] = new Vector(MathF.Cos(angle), MathF.Sin(angle));
            }

            return cache;
        }

        private void UpdateVertices()
        {   
            // Update vertex buffer in-place using cached unit circle directions.
            // Avoids allocations, avoids math overhead, and keeps memory stable.
            for (int i = 0; i < Points; i++)
            {
                var dir = UnitCircleCache[i];
                Vertices[i] = new Vector(
                    Center.X + Radius * dir.X,
                    Center.Y + Radius * dir.Y
                );
            }
        }

        public void SetCenter(float x, float y)
        {   
            // Update center without recreating the circle.
            Center = new Vector(x, y);

            // Recalculate vertex positions based on the new center.
            UpdateVertices();
        }
    }
}