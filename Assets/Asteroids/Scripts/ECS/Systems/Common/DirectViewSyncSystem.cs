using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class DirectViewSyncSystem : ISystem
    {
        public World World { get; set; }
        private Filter syncFilter;

        public void OnAwake()
        {
            syncFilter = World.Filter
                .With<PositionComponent>()
                .With<RotationComponent>()
                .With<TransformRefComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in syncFilter)
            {
                ref var position = ref entity.GetComponent<PositionComponent>();
                ref var rotation = ref entity.GetComponent<RotationComponent>();
                ref var transformRef = ref entity.GetComponent<TransformRefComponent>();

                if (transformRef.value != null)
                {
                    transformRef.value.position = position.value;
                    transformRef.value.rotation = Quaternion.Euler(0, 0, rotation.angle);
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
