using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class MovementSystem : ISystem
    {
        public World World { get; set; }
        private Filter filter;

        public void OnAwake()
        {
            filter = World.Filter
                .With<PositionComponent>()
                .With<VelocityComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in filter)
            {
                ref var pos = ref entity.GetComponent<PositionComponent>();
                ref var vel = ref entity.GetComponent<VelocityComponent>();

                pos.value += vel.value * deltaTime;
            }
        }

        public void Dispose()
        {
        }
    }
}
