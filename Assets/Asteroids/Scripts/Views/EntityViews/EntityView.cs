using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.Views
{
    public class EntityView : MonoBehaviour
    {
        public World World { get; private set; }
        public Entity Entity { get; private set; }
        public bool IsInitialized => World != null;

        public virtual void Initialize(World world, Entity entity)
        {
            World = world;
            Entity = entity;
        }

        public virtual void Deinitialize()
        {
            World = null;
            Entity = default;
        }

        protected virtual void OnDisable()
        {
            // Automatically clear state when returned to pool or disabled
            Deinitialize();
        }

        protected virtual void OnDrawGizmos()
        {
            if (IsInitialized && !Entity.IsDisposed() && Entity.Has<Asteroids.ECS.CollisionRadiusComponent>())
            {
                float radius = Entity.GetComponent<Asteroids.ECS.CollisionRadiusComponent>().radius;
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(transform.position, radius);
            }
        }
    }
}
