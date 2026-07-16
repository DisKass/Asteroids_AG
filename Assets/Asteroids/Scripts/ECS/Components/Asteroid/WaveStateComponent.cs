using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    public struct WaveStateComponent : IComponent
    {
        public int currentWave;
        public float timer;
        public bool isWaiting;
    }
}
