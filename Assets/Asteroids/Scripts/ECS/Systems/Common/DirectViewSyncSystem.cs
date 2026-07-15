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
                ref var pos = ref entity.GetComponent<PositionComponent>();
                ref var rot = ref entity.GetComponent<RotationComponent>();
                ref var transformRef = ref entity.GetComponent<TransformRefComponent>();

                if (transformRef.value != null)
                {
                    transformRef.value.position = pos.value;
                    transformRef.value.rotation = Quaternion.Euler(0, 0, rot.angle);
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
