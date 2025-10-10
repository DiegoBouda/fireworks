using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;

namespace FireworksTests
{
    [TestClass]
    public class ParticleTests
    {
        [TestMethod]
        public void Constructor_InitializesPropertiesCorrectly()
        {
            float x = 1f, y = 2f;
            Colour colour = new Colour(255, 0, 0);
            int lifespan = 5;

            var particle = ParticleFactory.CreateParticle(x, y, colour, lifespan);

            Assert.AreEqual(new Vector(x, y), particle.Position);
            Assert.AreEqual(colour, particle.Colour);
            Assert.AreEqual(new Vector(0, 0), particle.Velocity);
            Assert.AreEqual(new Vector(0, 0), particle.Acceleration);
            Assert.IsFalse(particle.Done);
            Assert.IsNotNull(particle.Circle);
        }

        [TestMethod]
        public void ApplyGravity_AddsDownwardAcceleration()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 5);
            particle.ApplyGravity();
            Assert.AreEqual(new Vector(0, 0.1f), particle.Acceleration);
        }

        [TestMethod]
        public void ApplyVelocity_AddsVelocityCorrectly()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 5);
            var velocity = new Vector(1f, -1f);
            particle.ApplyVelocity(velocity);
            Assert.AreEqual(velocity, particle.Velocity);
        }

        [TestMethod]
        public void Update_ChangesPositionAndVelocity()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 5);
            particle.ApplyVelocity(new Vector(1, 2));
            particle.ApplyGravity();

            particle.Update();

            Assert.AreEqual(new Vector(1, 2.1f), particle.Velocity); 
            Assert.AreEqual(new Vector(1, 2.1f), particle.Position); 
            Assert.AreEqual(new Vector(0, 0), particle.Acceleration);
            Assert.IsFalse(particle.Done);
        }

        [TestMethod]
        public void Update_MarksParticleDone_WhenLifespanZero()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 1);
            particle.Update();
            particle.Update();
            Assert.IsTrue(particle.Done);
        }

        [TestMethod]
        public void Particle_CanHaveZeroLifespan()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 0);
            particle.Update();
            Assert.IsTrue(particle.Done);
        }

        [TestMethod]
        public void Particle_CanHandleNegativeVelocity()
        {
            var particle = ParticleFactory.CreateParticle(0, 0, new Colour(0, 0, 0), 5);
            particle.ApplyVelocity(new Vector(-5, -3));
            particle.Update();
            Assert.AreEqual(new Vector(-5, -3), particle.Position);
        }
    }
}