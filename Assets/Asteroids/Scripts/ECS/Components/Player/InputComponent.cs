using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct InputComponent : IComponent
    {
        public float rotation;  // -1 to 1 (left to right)
        public float thrust;    // 0 to 1 (none to full forward thrust)
        public bool isShooting; // whether shooting input is active
    }
}
