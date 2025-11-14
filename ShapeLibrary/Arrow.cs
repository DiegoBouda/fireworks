namespace ShapeLibrary
{
    internal class Arrow : IArrow
    {
        public float X { get; }
        public float Y { get; }
        public float ShaftWidth { get; }
        public float ShaftHeight { get; }
        public float HeadWidth { get; }
        public float HeadHeight { get; }

        public Colour Colour { get; }
        public List<Vector> Vertices { get; }

        public Arrow(
            float x, float y,
            float shaftWidth,
            float shaftHeight,
            float headWidth,
            float headHeight,
            Colour colour)
        {
            if (shaftWidth <= 0 || shaftHeight <= 0 
                || headWidth <= 0  || headHeight <= 0)
                throw new ArgumentException("Dimensions must be greater than zero.");

            X = x;
            Y = y;
            ShaftWidth = shaftWidth;
            ShaftHeight = shaftHeight;
            HeadWidth = headWidth;
            HeadHeight = headHeight;
            Colour = colour;

            float centerY = Y + shaftHeight / 2f;

            float headTop = centerY - headHeight / 2f;     
            float headBottom = centerY + headHeight / 2f;  

            Vertices = new List<Vector>
            {
                new Vector(X, Y),

                new Vector(X + shaftWidth, Y),

                new Vector(X + shaftWidth, headTop),

                new Vector(X + shaftWidth + headWidth, centerY),

                new Vector(X + shaftWidth, headBottom),

                new Vector(X + shaftWidth, Y + shaftHeight),

                new Vector(X, Y + shaftHeight)
            };
        }
    }
}