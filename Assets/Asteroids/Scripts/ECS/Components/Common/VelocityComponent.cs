using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct VelocityComponent : IComponent
    {
        public Vector2 value;
    }
}
