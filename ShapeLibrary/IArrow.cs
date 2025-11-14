namespace ShapeLibrary
{
    public interface IArrow : IShape
    {
        float X { get; }
        float Y { get; }

        float ShaftWidth { get; }
        float ShaftHeight { get; }

        float HeadWidth { get; }
        float HeadHeight { get; }
    }
}