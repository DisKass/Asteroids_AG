using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct GunComponent : IComponent
    {
        public float fireCooldown;   // Cooldown between shots in seconds
        public float cooldownTimer;  // Remaining cooldown time
    }
}
