using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShapeLibrary;

namespace ShapeLibraryTests
{
    [TestClass]
    public class ColourTests
    {
        [TestMethod]
        public void Constructor_ShouldClampValues()
        {
            var colour = new Colour(300, -20, 128);
            Assert.AreEqual(255, colour.Red);
            Assert.AreEqual(0, colour.Green);
            Assert.AreEqual(128, colour.Blue);
        }

        [TestMethod]
        public void Addition_ShouldClampAt255()
        {
            var c1 = new Colour(200, 200, 200);
            var c2 = new Colour(100, 100, 100);
            var result = c1 + c2;

            Assert.AreEqual(255, result.Red);
            Assert.AreEqual(255, result.Green);
            Assert.AreEqual(255, result.Blue);
        }

        [TestMethod]
        public void Subtraction_ShouldClampAt0()
        {
            var c1 = new Colour(50, 30, 10);
            var c2 = new Colour(100, 50, 25);
            var result = c1 - c2;

            Assert.AreEqual(0, result.Red);
            Assert.AreEqual(0, result.Green);
            Assert.AreEqual(0, result.Blue);
        }

        [TestMethod]
        public void Multiplication_ShouldClampAt255()
        {
            var c = new Colour(100, 200, 50);
            var result = c * 3;

            Assert.AreEqual(255, result.Red);
            Assert.AreEqual(255, result.Green);
            Assert.AreEqual(150, result.Blue);
        }

        [TestMethod]
        public void Equality_ShouldReturnTrueForSameValues()
        {
            var c1 = new Colour(10, 20, 30);
            var c2 = new Colour(10, 20, 30);

            Assert.IsTrue(c1 == c2);
            Assert.IsFalse(c1 != c2);
        }

        [TestMethod]
        public void Equality_ShouldReturnFalseForDifferentValues()
        {
            var c1 = new Colour(10, 20, 30);
            var c2 = new Colour(15, 25, 35);

            Assert.IsFalse(c1 == c2);
            Assert.IsTrue(c1 != c2);
        }

        [TestMethod]
        public void ToString_ShouldReturnExpectedFormat()
        {
            var c = new Colour(12, 34, 56);
            string expected = "Colour(R:12, G:34, B:56)";
            Assert.AreEqual(expected, c.ToString());
        }
    }
}