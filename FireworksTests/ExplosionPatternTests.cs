using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System.Linq;

[TestClass]
public class ExplosionPatternTests
{
    [TestMethod]
    public void ExplosionPattern_Properties_ShouldBeInRange()
    {
        var pattern = new ExplosionPattern();

        Assert.IsTrue(pattern.NumberOfParticles >= 60 && pattern.NumberOfParticles <= 100);
        Assert.IsTrue(pattern.LaunchVelocity.Y <= -8 && pattern.LaunchVelocity.Y >= -12);
        Assert.IsTrue(pattern.ExplosionVelocity.X >= -3 && pattern.ExplosionVelocity.X <= 3);
        Assert.IsTrue(pattern.ExplosionVelocity.Y >= -3 && pattern.ExplosionVelocity.Y <= 3);
    }
}