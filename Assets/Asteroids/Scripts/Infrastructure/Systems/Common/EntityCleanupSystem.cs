using Scellecs.Morpeh;
using Asteroids.ECS;
using UnityEngine;

namespace Asteroids.Infrastructure
{
    public class EntityCleanupSystem : ISystem
    {
        public World World { get; set; }
        private Filter destroyFilter;

        public void OnAwake()
        {
            destroyFilter = World.Filter
                .With<DestroyTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in destroyFilter)
            {
                if (entity.Has<TransformRefComponent>())
                {
                    ref var transformRef = ref entity.GetComponent<TransformRefComponent>();
                    if (transformRef.value != null)
                    {
                        if (entity.Has<PooledObjectComponent>())
                        {
                            ref var pooled = ref entity.GetComponent<PooledObjectComponent>();
                            if (pooled.pool != null)
                            {
                                pooled.pool.Release(transformRef.value.gameObject);
                            }
                            else
                            {
                                Object.Destroy(transformRef.value.gameObject);
                            }
                        }
                        else
                        {
                            Object.Destroy(transformRef.value.gameObject);
                        }
                    }
                }

                entity.Dispose();
            }
        }

        public void Dispose()
        {
        }
    }
}
