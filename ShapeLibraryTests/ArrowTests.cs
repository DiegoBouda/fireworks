using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;
using System;
using System.Linq;

namespace ShapeLibraryTests
{
    [TestClass]
    public class ArrowTests
    {
        [TestMethod]
        public void Factory_ShouldCreateArrowWithCorrectProperties()
        {
            float x = 10, y = 20;
            float shaftWidth = 30, shaftHeight = 40;
            float headWidth = 50, headHeight = 60;
            Colour color = new Colour(255, 0, 0);

            var arrow = ShapesFactory.CreateArrow(x, y, shaftWidth, shaftHeight, headWidth, headHeight, color);

            Assert.AreEqual(x, arrow.X);
            Assert.AreEqual(y, arrow.Y);
            Assert.AreEqual(shaftWidth, arrow.ShaftWidth);
            Assert.AreEqual(shaftHeight, arrow.ShaftHeight);
            Assert.AreEqual(headWidth, arrow.HeadWidth);
            Assert.AreEqual(headHeight, arrow.HeadHeight);
            Assert.AreEqual(color, arrow.Colour);
        }

        [TestMethod]
        public void FactoryArrow_ShouldHave7Vertices()
        {
            var arrow = ShapesFactory.CreateArrow(0, 0, 10, 20, 15, 25, new Colour(0, 255, 0));

            Assert.AreEqual(7, arrow.Vertices.Count);
        }

        [TestMethod]
        public void FactoryArrow_ShouldThrowException_OnInvalidDimensions()
        {
            Assert.ThrowsException<ArgumentException>(() => 
                ShapesFactory.CreateArrow(0, 0, -1, 10, 5, 5, new Colour(0, 0, 0))
            );

            Assert.ThrowsException<ArgumentException>(() => 
                ShapesFactory.CreateArrow(0, 0, 10, 10, 5, 0, new Colour(0, 0, 0))
            );
        }

        [TestMethod]
        public void FactoryArrow_Vertices_ShouldContainExpectedPoints()
        {
            var arrow = ShapesFactory.CreateArrow(0, 0, 2, 4, 3, 6, new Colour(0, 0, 255));

            Assert.AreEqual(0, arrow.Vertices[0].X);
            Assert.AreEqual(0, arrow.Vertices[0].Y);

            Assert.AreEqual(0, arrow.Vertices[6].X);
            Assert.AreEqual(4, arrow.Vertices[6].Y);
        }
    }
}