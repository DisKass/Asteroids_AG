using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct PositionComponent : IComponent
    {
        public Vector2 value;
    }
}
