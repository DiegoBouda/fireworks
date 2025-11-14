using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System.Linq;
using System.Collections.Generic;

namespace FireworksTests
{
    [TestClass]
    public class ShapeExplosionPatternTests
    {
        private class TestShape : IShape
        {
            public TestShape()
            {
                Vertices = new List<Vector>
                {
                    new Vector(0, 0),
                    new Vector(1, 0),
                    new Vector(1, 1),
                    new Vector(0, 1)
                };
                Colour = new Colour(255, 0, 0); 
            }

            public List<Vector> Vertices { get; }

            public Colour Colour { get; } 
        }

        [TestMethod]
        public void Constructor_ShouldCreateExplosionVectors()
        {
            var shape = new TestShape();
            var pattern = new ShapeExplosionPattern(shape);

            Assert.IsTrue(pattern.GetExplosionVectors().Any(), "Explosion vectors should not be empty");
        }

        [TestMethod]
        public void NumberOfParticles_ShouldMatchVectorCount()
        {
            var shape = new TestShape();
            var pattern = new ShapeExplosionPattern(shape);

            Assert.AreEqual(pattern.GetExplosionVectors().Count(), pattern.NumberOfParticles);
        }

        [TestMethod]
        public void ExplosionVelocity_ShouldReturnNonZeroVector()
        {
            var shape = new TestShape();
            var pattern = new ShapeExplosionPattern(shape);

            var velocity = pattern.ExplosionVelocity;

            Assert.IsFalse(velocity.X == 0 && velocity.Y == 0, "ExplosionVelocity should not be zero");
        }
    }
}