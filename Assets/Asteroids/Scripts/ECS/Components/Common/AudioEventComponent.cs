using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    public enum AudioEventType
    {
        Shoot,
        AsteroidExplosion,
        ShipExplosion
    }

    public struct AudioEventComponent : IComponent
    {
        public AudioEventType eventType;
    }
}
