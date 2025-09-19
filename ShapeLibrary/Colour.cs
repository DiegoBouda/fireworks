using System;

namespace ShapeLibrary;

public struct Colour
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }

    public Colour(int red, int green, int blue)
    {
        Red = Math.Clamp(red, 0, 255);
        Green = Math.Clamp(green, 0, 255);
        Blue = Math.Clamp(blue, 0, 255);
    }

    public static Colour operator +(Colour c1, Colour c2)
    {
        return new Colour(
            Math.Clamp(c1.Red + c2.Red, 0, 255),
            Math.Clamp(c1.Green + c2.Green, 0, 255),
            Math.Clamp(c1.Blue + c2.Blue, 0, 255)
        );
    }

    public static Colour operator -(Colour c1, Colour c2)
    {
        return new Colour(
            Math.Clamp(c1.Red - c2.Red, 0, 255),
            Math.Clamp(c1.Green - c2.Green, 0, 255),
            Math.Clamp(c1.Blue - c2.Blue, 0, 255)
        );
    }

    public static Colour operator *(Colour c, int factor)
    {
        return new Colour(
            Math.Clamp(c.Red * factor, 0, 255),
            Math.Clamp(c.Green * factor, 0, 255),
            Math.Clamp(c.Blue * factor, 0, 255)
        );
    }

    public static bool operator ==(Colour c1, Colour c2) =>
            c1.Red == c2.Red && c1.Green == c2.Green && c1.Blue == c2.Blue;

    public static bool operator !=(Colour c1, Colour c2) => !(c1 == c2);

    public override bool Equals(object? obj)
    {
        if (obj is Colour other)
            return this == other;
        return false;
    }

    public override int GetHashCode() =>
            HashCode.Combine(Red, Green, Blue);
    
    public override string ToString() => $"Colour(R:{Red}, G:{Green}, B:{Blue})";
    
}
