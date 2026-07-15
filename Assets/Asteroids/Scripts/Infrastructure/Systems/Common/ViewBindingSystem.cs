using Scellecs.Morpeh;
using Asteroids.ECS;
using Asteroids.Views;
using UnityEngine;

namespace Asteroids.Infrastructure
{
    public class ViewBindingSystem : ISystem
    {
        public World World { get; set; }
        private Filter unboundViewFilter;

        public void OnAwake()
        {
            unboundViewFilter = World.Filter
                .With<TransformRefComponent>()
                .Without<ViewBoundTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in unboundViewFilter)
            {
                ref var transformRef = ref entity.GetComponent<TransformRefComponent>();
                if (transformRef.value != null)
                {
                    var entityView = transformRef.value.GetComponent<EntityView>();
                    if (entityView != null && !entityView.IsInitialized)
                    {
                        entityView.Initialize(World, entity);
                    }
                }
                
                // Mark entity as bound so it is excluded from this filter in future frames (O(1) optimization)
                entity.AddComponent<ViewBoundTag>();
            }
        }

        public void Dispose()
        {
        }
    }
}
