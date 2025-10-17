using System;
using ShapeLibrary;

namespace Fireworks
{
    public class ExplosionPattern : IExplosionPattern
    {
        private static readonly Random _random = new();

        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }

        public ExplosionPattern()
        {
            NumberOfParticles = _random.Next(60, 101);

            float launchY = (float)(_random.NextDouble() * -4 - 8); 
            LaunchVelocity = new Vector(0, launchY);

            float explosionX = (float)(_random.NextDouble() * 6 - 3);
            float explosionY = (float)(_random.NextDouble() * -6 + 3);
            ExplosionVelocity = new Vector(explosionX, explosionY);
        }
    }
}