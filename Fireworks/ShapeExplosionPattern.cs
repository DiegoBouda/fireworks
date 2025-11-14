using System;
using System.Collections.Generic;
using ShapeLibrary;

namespace Fireworks
{
    public class ShapeExplosionPattern : IExplosionPattern
    {
        private readonly List<Vector> _explosionVectors = new();
        private readonly Random _random = new();
        private readonly double _baseMagnitude;

        public int NumberOfParticles => _explosionVectors.Count;

        public Vector LaunchVelocity { get; } = new Vector(0, -10);

        public Vector ExplosionVelocity
        {
            get
            {
                if (_explosionVectors.Count == 0)
                    return new Vector(0, 0);

                float totalX = 0;
                float totalY = 0;

                foreach (var vec in _explosionVectors)
                {
                    totalX += vec.X;
                    totalY += vec.Y;
                }

                return new Vector(totalX / _explosionVectors.Count, totalY / _explosionVectors.Count);
            }
        }

        public ShapeExplosionPattern(IShape shape, double baseMagnitude = 5.0)
        {
            _baseMagnitude = baseMagnitude;
            GenerateExplosionVectors(shape);
        }

        private void GenerateExplosionVectors(IShape shape)
        {
            float sumX = 0, sumY = 0;
            foreach (var v in shape.Vertices)
            {
                sumX += v.X;
                sumY += v.Y;
            }
            Vector center = new(sumX / shape.Vertices.Count, sumY / shape.Vertices.Count);

            int vertexCount = shape.Vertices.Count;
            int samplesPerEdge = Math.Max(1, 200 / vertexCount);  
            samplesPerEdge = Math.Clamp(samplesPerEdge, 2, 40);  

            for (int i = 0; i < vertexCount; i++)
            {
                Vector a = shape.Vertices[i];
                Vector b = shape.Vertices[(i + 1) % vertexCount];

                for (int s = 0; s < samplesPerEdge; s++)
                {
                    float t = s / (float)samplesPerEdge;

                    float x = a.X + (b.X - a.X) * t;
                    float y = a.Y + (b.Y - a.Y) * t;
                    Vector point = new(x, y);

                    Vector direction = point - center;

                    if (direction.X == 0 && direction.Y == 0)
                        continue;

                    double angleVariation = (_random.NextDouble() - 0.5) * (Math.PI / 10);
                    double cos = Math.Cos(angleVariation);
                    double sin = Math.Sin(angleVariation);

                    float rotX = (float)(direction.X * cos - direction.Y * sin);
                    float rotY = (float)(direction.X * sin + direction.Y * cos);
                    Vector rotated = new(rotX, rotY);

                    double magVar = _baseMagnitude * (0.7 + 0.6 * _random.NextDouble());

                    Vector finalVec = rotated * (float)(magVar * 0.02f);

                    _explosionVectors.Add(finalVec);
                }
            }
        }

        public IEnumerable<Vector> GetExplosionVectors()
        {
            return _explosionVectors;
        }
    }
}