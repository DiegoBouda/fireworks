using System;

namespace ShapeLibrary;

public struct Vector
{
    public float X { get; }
    public float Y { get; }

    public Vector(float x, float y)
    {
        X = x;
        Y = y;
    }

    public Vector(Vector v)
    {
        X = v.X;
        Y = v.Y;
    }

    public static Vector operator +(Vector v1, Vector v2)
    {
        return new Vector(v1.X + v2.X, v1.Y + v2.Y);
    }


    public static Vector operator -(Vector v1, Vector v2)
    {
        return new Vector(v1.X - v2.X, v1.Y - v2.Y);
    }

    public static Vector operator *(Vector v, float factor)
    {
        return new Vector(v.X * factor, v.Y * factor);
    }

    public static Vector operator /(Vector v, float divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("Cannot divide vector by zero.");
        return new Vector(v.X / divisor, v.Y / divisor);
    }

    public static float VectorMagnitude(Vector v)
    {
        return MathF.Sqrt(v.X * v.X + v.Y * v.Y);
    }

    public static Vector Normalize(Vector v)
    {
        float magnitude = VectorMagnitude(v);
        if (magnitude == 0)
            throw new InvalidOperationException("Cannot normalize a zero vector.");
        return v / magnitude;
    }
    
    public override string ToString() => $"Vector(X:{X}, Y:{Y})";

}