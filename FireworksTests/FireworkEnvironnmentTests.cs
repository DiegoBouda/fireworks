using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Fireworks;
using ShapeLibrary;

[TestClass]
public class FireworkEnvironmentTests
{
    [TestMethod]
    public void AddFirework_ShouldLaunchAndAddToList()
    {
        var env = new FireworkEnvironment();
        var firework = FireworkFactory.CreateRandomFirework(500, 800);

        env.AddFirework(firework);

        Assert.AreEqual(1, env.Fireworks.Count);
        Assert.IsTrue(firework.Launcher.Velocity.Y != 0); 
    }

    [TestMethod]
    public void Update_ShouldCallUpdateOnAllFireworks()
    {
        var env = new FireworkEnvironment();
        var firework1 = FireworkFactory.CreateRandomFirework(500, 800);
        var firework2 = FireworkFactory.CreateRandomFirework(500, 800);

        env.AddFirework(firework1);
        env.AddFirework(firework2);

        env.Update();

        Assert.IsTrue(firework1.Launcher.Velocity.Y != 0);
        Assert.IsTrue(firework2.Launcher.Velocity.Y != 0);
    }

    [TestMethod]
    public void Clear_ShouldEmptyList_WhenCountExceeds50()
    {
        var env = new FireworkEnvironment();

        for (int i = 0; i < 51; i++)
        {
            env.AddFirework(FireworkFactory.CreateRandomFirework(500, 800));
        }

        env.Clear();

        Assert.AreEqual(0, env.Fireworks.Count);
    }

    [TestMethod]
    public void Clear_ShouldNotEmptyList_WhenCount50OrLess()
    {
        var env = new FireworkEnvironment();

        for (int i = 0; i < 50; i++)
        {
            env.AddFirework(FireworkFactory.CreateRandomFirework(500, 800));
        }

        env.Clear();

        Assert.AreEqual(50, env.Fireworks.Count);
    }
}