using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Pool;

namespace Asteroids.ECS
{
    public struct PooledObjectComponent : IComponent
    {
        public IObjectPool<GameObject> pool;
    }
}
