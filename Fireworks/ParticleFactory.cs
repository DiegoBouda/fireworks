using ShapeLibrary;

namespace Fireworks
{
    public static class ParticleFactory
    {
        public static IParticle CreateParticle(float x, float y, Colour colour, int lifespan)
        {
            return new Particle(x, y, colour, lifespan); 
        }
    }
}