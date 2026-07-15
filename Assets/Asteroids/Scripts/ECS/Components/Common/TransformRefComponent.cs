using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    [System.Serializable]
    public struct TransformRefComponent : IComponent
    {
        public Transform value;
    }
}
