using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    public enum AsteroidSize
    {
        Large,
        Medium,
        Small
    }

    [System.Serializable]
    public struct AsteroidComponent : IComponent
    {
        public AsteroidSize size;
    }
}
