using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct RotationComponent : IComponent
    {
        public float angle; // Orientation in degrees
    }
}
