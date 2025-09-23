using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;

namespace ShapeLibraryTests
{
    [TestClass]
    public class VectorTests
    {
        [TestMethod]
        public void Constructor_AssignsValues()
        {
            var v = new Vector(3.5f, -2.1f);
            Assert.AreEqual(3.5f, v.X);
            Assert.AreEqual(-2.1f, v.Y);
        }

        [TestMethod]
        public void CopyConstructor_CopiesValues()
        {
            var v1 = new Vector(2, 4);
            var v2 = new Vector(v1);
            Assert.AreEqual(v1.X, v2.X);
            Assert.AreEqual(v1.Y, v2.Y);
        }

        [TestMethod]
        public void AdditionOperator_WorksCorrectly()
        {
            var v1 = new Vector(1, 2);
            var v2 = new Vector(3, 4);
            var result = v1 + v2;

            Assert.AreEqual(4, result.X);
            Assert.AreEqual(6, result.Y);
        }

        [TestMethod]
        public void SubtractionOperator_WorksCorrectly()
        {
            var v1 = new Vector(5, 7);
            var v2 = new Vector(2, 3);
            var result = v1 - v2;

            Assert.AreEqual(3, result.X);
            Assert.AreEqual(4, result.Y);
        }

        [TestMethod]
        public void MultiplicationOperator_WorksCorrectly()
        {
            var v = new Vector(2, -3);
            var result = v * 2;

            Assert.AreEqual(4, result.X);
            Assert.AreEqual(-6, result.Y);
        }

        [TestMethod]
        public void DivisionOperator_WorksCorrectly()
        {
            var v = new Vector(8, -4);
            var result = v / 2;

            Assert.AreEqual(4, result.X);
            Assert.AreEqual(-2, result.Y);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void DivisionOperator_ByZero_ThrowsException()
        {
            var v = new Vector(1, 2);
            var _ = v / 0;
        }

        [TestMethod]
        public void Magnitude_WorksCorrectly()
        {
            var v = new Vector(3, 4);
            var mag = Vector.VectorMagnitude(v);

            Assert.AreEqual(5.0f, mag, 0.0001f);
        }

        [TestMethod]
        public void Normalize_WorksCorrectly()
        {
            var v = new Vector(3, 4);
            var normalized = Vector.Normalize(v);

            Assert.AreEqual(0.6f, normalized.X, 0.0001f);
            Assert.AreEqual(0.8f, normalized.Y, 0.0001f);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Normalize_ZeroVector_ThrowsException()
        {
            var zero = new Vector(0, 0);
            var _ = Vector.Normalize(zero);
        }
    }
}