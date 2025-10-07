using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

using ShapeLibrary;
using System.Drawing;

namespace ShapeLibrary.Tests
{
    [TestClass]
    public class RectangleTests
    {
        public static Colour colour = new Colour(255, 0, 0);  
        
        [TestMethod]
        public void Constructor_ValidInputs_ShouldSetPropertiesCorrectly()
        {
            float x = 10f;
            float y = 20f;
            float width = 30f;
            float height = 40f;
            

            var rectangle = ShapesFactory.CreateRectangle(x, y, width, height, colour);

            Assert.AreEqual(x, rectangle.X);
            Assert.AreEqual(y, rectangle.Y);
            Assert.AreEqual(width, rectangle.Width);
            Assert.AreEqual(height, rectangle.Height);
            Assert.AreEqual(colour, rectangle.Colour);
        }

        [TestMethod]
        public void Constructor_ValidInputs_ShouldGenerateCorrectVertices()
        {
            float x = 0f;
            float y = 0f;
            float width = 5f;
            float height = 10f;

            var rectangle = ShapesFactory.CreateRectangle(x, y, width, height, colour);

            var expectedVertices = new List<Vector>
            {
                new Vector(0, 0),
                new Vector(5, 0),
                new Vector(5, 10),
                new Vector(0, 10)
            };

            Assert.AreEqual(expectedVertices.Count, rectangle.Vertices.Count);

            for (int i = 0; i < expectedVertices.Count; i++)
            {
                Assert.AreEqual(expectedVertices[i].X, rectangle.Vertices[i].X);
                Assert.AreEqual(expectedVertices[i].Y, rectangle.Vertices[i].Y);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WidthZero_ShouldThrowArgumentException()
        {
            float x = 0;
            float y = 0;
            float width = 0; 
            float height = 10;

            var rectangle = ShapesFactory.CreateRectangle(x, y, width, height, colour);

        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_HeightZero_ShouldThrowArgumentException()
        {
            float x = 0;
            float y = 0;
            float width = 10;
            float height = 0; 

            var rectangle = ShapesFactory.CreateRectangle(x, y, width, height, colour);

        }

        [TestMethod]
        public void Constructor_NegativeDimensions_ShouldThrowArgumentException()
        {

            Assert.ThrowsException<ArgumentException>(() => ShapesFactory.CreateRectangle(0, 0, -5, 10, colour));
            Assert.ThrowsException<ArgumentException>(() => ShapesFactory.CreateRectangle(0, 0, 5, -10, colour));
        }
    }
}