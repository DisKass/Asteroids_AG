using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class MovementSystem : ISystem
    {
        public World World { get; set; }
        private Filter movableFilter;

        public void OnAwake()
        {
            movableFilter = World.Filter
                .With<PositionComponent>()
                .With<VelocityComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in movableFilter)
            {
                ref var position = ref entity.GetComponent<PositionComponent>();
                ref var velocity = ref entity.GetComponent<VelocityComponent>();

                position.value += velocity.value * deltaTime;
            }
        }

        public void Dispose()
        {
        }
    }
}
