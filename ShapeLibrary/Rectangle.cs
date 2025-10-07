namespace ShapeLibrary;

internal class Rectangle : IRectangle
{
    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }
    public List<Vector> Vertices { get; }
    public Colour Colour { get; }


    public Rectangle(float x, float y, float width, float height, Colour colour)
    {
        if (width <= 0)
            throw new ArgumentException("Width must be greater than zero.", nameof(width));
        if (height <= 0)
            throw new ArgumentException("Height must be greater than zero.", nameof(height));

        X = x;
        Y = y;
        Width = width;
        Height = height;
        Colour = colour;

        Vertices = new List<Vector>
        {
            new Vector(X, Y), 
            new Vector(X + Width, Y), 
            new Vector(X + Width, Y + Height), 
            new Vector(X, Y + Height)
        };
    }
}