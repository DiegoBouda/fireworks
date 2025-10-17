using ShapeLibrary;

namespace Fireworks
{
    public static class FireworkFactory
    {
        private static readonly Random _random = new();

        public static IFirework CreateFirework(int width, int height, Colour colour, IExplosionPattern pattern)
        {
            return new Firework(width, height, colour, pattern);
        }

        public static IFirework CreateFirework(int width, int height, float x, float y, Colour colour, int lifespan, IExplosionPattern pattern)
        {
            return new Firework(width, height, x, y, colour, lifespan, pattern);
        }

        public static IFirework CreateRandomFirework(int width, int height)
        {
            var colour = new Colour(_random.Next(256), _random.Next(256), _random.Next(256));
            var pattern = new ExplosionPattern();
            return new Firework(width, height, colour, pattern);
        }
    }
}