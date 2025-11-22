using ShapeLibrary;

namespace Fireworks
{
    internal class Firework : IFirework
    {
        private readonly Random _random = new();
        public int Width { get; }
        public int Height { get; }
        public Colour Colour { get; }
        public IExplosionPattern ExplosionPattern { get; }

        public bool Exploded { get; private set; }
        public IParticle Launcher { get; private set; }
        public List<IParticle> Particles { get; private set; } = new();

        private bool _hasTarget = false;
        private float _targetX;
        private float _targetY;

        public Firework(int width, int height, Colour colour, IExplosionPattern explosionPattern)
        {
            Width = width;
            Height = height;
            Colour = colour;
            ExplosionPattern = explosionPattern;

            float x = (float)_random.NextDouble() * Width;
            float y = Height;
            int lifespan = _random.Next(50, 100);

            Launcher = new Particle(x, y, Colour, lifespan);
        }

        public Firework(int width, int height, float x, float y, Colour colour, int lifespan, IExplosionPattern explosionPattern)
        {
            Width = width;
            Height = height;
            Colour = colour;
            ExplosionPattern = explosionPattern;

            Launcher = new Particle(x, y, Colour, lifespan);
        }

        public void Launch()
        {
            Launcher.ApplyVelocity(ExplosionPattern.LaunchVelocity);
        }

        public void Update()
        {
            if (!Exploded)
            {
                Launcher.ApplyGravity();
                Launcher.Update();

                if (Launcher.Done || (_hasTarget && HasReachedTarget()))
                    Explode();
            }
            else
            {
                for (int i = Particles.Count - 1; i >= 0; i--)
                {
                    Particles[i].ApplyGravity();
                    Particles[i].Update();

                    if (Particles[i].Done)
                        Particles.RemoveAt(i);
                }
            }
        }

        private void Explode()
        {
            Exploded = true;

            Vector position = Launcher.Position;
            Vector launcherVelocity = Launcher.Velocity;

            if (ExplosionPattern is ShapeExplosionPattern shapePattern)
            {
                foreach (var vec in shapePattern.GetExplosionVectors())
                {
                    var particle = new Particle(position.X, position.Y, Colour, _random.Next(50, 100));

                    particle.ApplyVelocity(new Vector(
                        launcherVelocity.X + vec.X,
                        launcherVelocity.Y + vec.Y
                    ));

                    Particles.Add(particle);
                }
            }
            else
            {
                int particleCount = ExplosionPattern.NumberOfParticles;
                Vector avgVec = ExplosionPattern.ExplosionVelocity;

                for (int i = 0; i < particleCount; i++)
                {
                    var particle = new Particle(position.X, position.Y, Colour, _random.Next(50, 100));

                    float randX = avgVec.X + (float)(_random.NextDouble() * 2 - 1);
                    float randY = avgVec.Y + (float)(_random.NextDouble() * 2 - 1);

                    particle.ApplyVelocity(new Vector(
                        launcherVelocity.X + randX,
                        launcherVelocity.Y + randY
                    ));

                    Particles.Add(particle);
                }
            }
        }

        private bool HasReachedTarget()
        {
            Vector pos = Launcher.Position;

            float dx = pos.X - _targetX;
            float dy = pos.Y - _targetY;

            return dx * dx + dy * dy < 16f;
        }

        public void LaunchToward(float targetX, float targetY)
        {
            _hasTarget = true;
            _targetX = targetX;
            _targetY = targetY;

            Vector start = Launcher.Position;

            float dx = targetX - start.X;
            float dy = targetY - start.Y;

            float length = MathF.Sqrt(dx * dx + dy * dy);
            if (length < 0.001f)
                length = 0.001f;

            float speed = 4f;

            float vx = dx / length * speed;
            float vy = dy / length * speed;

            Launcher.ApplyVelocity(new Vector(vx, vy));
        }
    }
}