namespace Fireworks;
using ShapeLibrary;

internal class Particle : IParticle
{
    public Vector Acceleration { get; private set; }
    public Vector Velocity { get; private set; }
    public Vector Position { get; private set; }
    public ICircle Circle { get; private set; }
    public Colour Colour { get; private set; }
    public bool Done { get; private set; }

    private int _lifespan;

    public Particle(float x, float y, Colour colour, int lifespan)
    {
        Position = new Vector(x, y);
        Colour = colour;
        _lifespan = lifespan;
        Velocity = new Vector(0, 0);
        Acceleration = new Vector(0, 0);
        Circle = ShapesFactory.CreateCircle(x, y, 5, colour);
    }

     /// <summary>
        /// Sets the acceleration due to gravity. Note, this should be set to a constant
        /// </summary>
    public void ApplyGravity()
    {
        Acceleration += new Vector(0, 0.1f);
    }
    
    /// <summary>
    /// Adds the velocity to the particle
    /// </summary>
    /// <param name="velocity">The velocity to be added to the particle</param>
    public void ApplyVelocity(Vector velocity)
    {
        Velocity += velocity;
    }

    /// <summary>
    /// Updates the position, velocity, and acceleration of the particle. 
    /// Also updates the position of the circle.
    /// Updates the lifespan by decreasing it by 1
    /// </summary>
    public void Update()
    {
        Velocity += Acceleration;
        Position += Velocity;
        Acceleration = new Vector(0, 0);

        // Move the circle without reallocating it.
        Circle.SetCenter(Position.X, Position.Y);
        _lifespan--;

        if (_lifespan <= 0)
            Done = true;
    }
}
