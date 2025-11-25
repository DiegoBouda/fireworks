using Fireworks;
using ShapeLibrary;
using System.Diagnostics;

public class Program
{
    static void Main(string[] args)
    {
        const int fireworksPerRun = 50;
        const int iterations = 5;
        var rng = new Random();
        double totalMs = 0;

        for (int i = 0; i < iterations; i++)
        {
            var env = new FireworkEnvironment();
            var stopwatch = new Stopwatch();

            stopwatch.Start();
            for (int j = 0; j < fireworksPerRun; j++)
            {
                var firework = FireworkFactory.CreateFirework(
                    800, 
                    600,
                    new Colour(rng.Next(256), rng.Next(256), rng.Next(256)),
                    new ExplosionPattern() 
                );

                env.AddFirework(firework);
            }
            stopwatch.Stop();

            Console.WriteLine($"Iteration {i + 1}: AddFirework = {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Restart();
            while (!AllFireworksDone(env))
            {
                env.Update();
            }
            stopwatch.Stop();

            Console.WriteLine($"Iteration {i + 1}: UpdateToCompletion = {stopwatch.ElapsedMilliseconds} ms");
            totalMs += stopwatch.ElapsedMilliseconds;

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
        }

        double avgMs = totalMs / iterations;
        Console.WriteLine($"\nAverage UpdateToCompletion time: {avgMs} ms");
    }

    static bool AllFireworksDone(FireworkEnvironment env)
    {
        foreach (var fw in env.Fireworks)
        {
            if (!fw.Exploded || fw.Particles.Count > 0)
                return false;
        }
        return true;
    }
}