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
            var center = new Vector(sumX / shape.Vertices.Count, sumY / shape.Vertices.Count);

            foreach (var vertex in shape.Vertices)
            {
                Vector direction = vertex - center;

                float mag = Vector.VectorMagnitude(direction);
                if (mag > 0)
                    direction = new Vector(direction.X / mag, direction.Y / mag);

                double magnitudeVariation = _baseMagnitude * (0.8 + 0.4 * _random.NextDouble());
                double angleVariation = (_random.NextDouble() - 0.5) * Math.PI / 12;

                double cos = Math.Cos(angleVariation);
                double sin = Math.Sin(angleVariation);
                float rotatedX = (float)(direction.X * cos - direction.Y * sin);
                float rotatedY = (float)(direction.X * sin + direction.Y * cos);

                Vector randomizedDir = new(rotatedX, rotatedY);
                Vector explosionVec = randomizedDir * (float)magnitudeVariation;

                _explosionVectors.Add(explosionVec);
            }
        }

        public IEnumerable<Vector> GetExplosionVectors()
        {
            return _explosionVectors;
        }
    }
}