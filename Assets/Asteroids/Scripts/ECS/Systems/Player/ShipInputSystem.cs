using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class ShipInputSystem : ISystem
    {
        public World World { get; set; }
        private Filter shipFilter;
        private readonly ShipConfig shipConfig;

        public ShipInputSystem(ShipConfig shipConfig)
        {
            this.shipConfig = shipConfig;
        }

        public void OnAwake()
        {
            shipFilter = World.Filter
                .With<ShipTag>()
                .With<InputComponent>()
                .With<RotationComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in shipFilter)
            {
                ref var input = ref entity.GetComponent<InputComponent>();
                ref var rotation = ref entity.GetComponent<RotationComponent>();

                // Rotate ship (counter-clockwise is positive angle in Unity 2D)
                rotation.angle -= input.rotation * shipConfig.rotationSpeed * deltaTime;
            }
        }

        public void Dispose()
        {
        }
    }
}
