namespace ShapeLibrary;

public class ShapesFactory
{
    public static ICircle CreateCircle(float x, float y, float radius, Colour colour)
    {
        return new Circle(x, y, radius, colour);
    }

    public static IRectangle CreateRectangle(float x, float y, float width, float height, Colour colour)
    {
        return new Rectangle(x, y, width, height, colour);
    }

    public static IArrow CreateArrow(
        float x, 
        float y, 
        float shaftWidth, 
        float shaftHeight, 
        float headWidth, 
        float headHeight, 
        Colour colour)
    {
        return new Arrow(
            x, 
            y, 
            shaftWidth, 
            shaftHeight, 
            headWidth, 
            headHeight, 
            colour
        );
    }
}