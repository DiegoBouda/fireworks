using System.Collections.Generic;

namespace Fireworks
{
    public class FireworkEnvironment
    {
        private readonly List<IFirework> _fireworks = new();
        public IReadOnlyList<IFirework> Fireworks => _fireworks.AsReadOnly();

        public void AddFirework(IFirework firework)
        {
            firework.Launch();
            _fireworks.Add(firework);
        }

        public void Update()
        {
            foreach (var firework in _fireworks)
            {
                firework.Update();
            }
        }

        public void Clear()
        {
            if (_fireworks.Count > 50)
            {
                _fireworks.Clear();
            }
        }
    }
}