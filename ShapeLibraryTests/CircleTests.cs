using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

using ShapeLibrary;

namespace ShapeLibrary.Tests
{
    [TestClass]
    public class CircleTests
    {
        public static Colour colour = new Colour(0, 0, 255);

        [TestMethod]
        public void Constructor_ValidInputs_ShouldSetPropertiesCorrectly()
        {
            float x = 10f;
            float y = 20f;
            float radius = 15f;

            var circle = ShapesFactory.CreateCircle(x, y, radius, colour);

            Assert.AreEqual(x, circle.Center.X);
            Assert.AreEqual(y, circle.Center.Y);
            Assert.AreEqual(radius, circle.Radius);
            Assert.AreEqual(colour, circle.Colour);
        }

        [TestMethod]
        public void Constructor_ValidInputs_ShouldGenerateVertices()
        {
            float x = 0f;
            float y = 0f;
            float radius = 5f;

            var circle = ShapesFactory.CreateCircle(x, y, radius, colour);

            Assert.IsNotNull(circle.Vertices);
            Assert.IsTrue(circle.Vertices.Count > 0, "Vertices list should not be empty.");

            foreach (var vertex in circle.Vertices)
            {
                float dx = vertex.X - x;
                float dy = vertex.Y - y;
                float distance = MathF.Sqrt(dx * dx + dy * dy);
                Assert.AreEqual(radius, distance, 0.01f, "Vertex distance from center should match radius.");
            }
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_RadiusZero_ShouldThrowArgumentException()
        {
            ShapesFactory.CreateCircle(0, 0, 0, colour);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_NegativeRadius_ShouldThrowArgumentException()
        {
            ShapesFactory.CreateCircle(0, 0, -5, colour);
        }
    }
}