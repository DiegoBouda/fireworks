using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;
using System.Linq;

namespace FireworksTests
{
    [TestClass]
    public class FireworkFactoryTests
    {
        private IExplosionPattern CreateTestPattern()
        {
            return new ExplosionPattern(); 
        }

        [TestMethod]
        public void FireworkFactory_CreateRandomFirework_ShouldHaveLauncherAndPattern()
        {
            int width = 500;
            int height = 800;

            var firework = FireworkFactory.CreateRandomFirework(width, height);

            Assert.IsNotNull(firework.Launcher);
            Assert.IsFalse(firework.Exploded);
            Assert.IsTrue(firework.Particles.Count == 0);
        }

        [TestMethod]
        public void Firework_Launch_ShouldChangeLauncherVelocity()
        {
            var firework = FireworkFactory.CreateRandomFirework(500, 800);
            var initialVelocity = firework.Launcher.Velocity;

            firework.Launch();

            Assert.AreNotEqual(initialVelocity, firework.Launcher.Velocity);
        }

        [TestMethod]
        public void Firework_Update_ShouldExplode_WhenLauncherDone()
        {
            var firework = FireworkFactory.CreateRandomFirework(500, 800);

            while (!firework.Launcher.Done)
                firework.Launcher.Update();

            firework.Update();

            Assert.IsTrue(firework.Exploded);
            Assert.IsTrue(firework.Particles.Count >= 60 && firework.Particles.Count <= 100);
        }

        [TestMethod]
        public void Firework_Update_ShouldUpdateParticlesAndRemoveDoneParticles()
        {
            var firework = FireworkFactory.CreateRandomFirework(500, 800);

            while (!firework.Launcher.Done)
                firework.Launcher.Update();

            firework.Update();

            Assert.IsTrue(firework.Particles.Count > 0);

            while (firework.Particles.Count > 0)
                firework.Update();

            Assert.AreEqual(0, firework.Particles.Count);
        }

        [TestMethod]
        public void Firework_MultipleUpdates_ShouldKeepParticlesMoving()
        {
            var firework = FireworkFactory.CreateRandomFirework(500, 800);

            firework.Launch();
            while (!firework.Launcher.Done)
                firework.Launcher.Update();

            firework.Update();

            var initialPositions = firework.Particles.Select(p => p.Position).ToList();

            firework.Update(); 
            var updatedPositions = firework.Particles.Select(p => p.Position).ToList();

            bool anyMoved = false;
            for (int i = 0; i < initialPositions.Count; i++)
            {
                if (initialPositions[i].X != updatedPositions[i].X)
                {
                    anyMoved = true;
                    break;
                }
            }

            Assert.IsTrue(anyMoved);
        }
    }
}