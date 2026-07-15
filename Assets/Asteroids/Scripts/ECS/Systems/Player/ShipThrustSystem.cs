using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class ShipThrustSystem : ISystem
    {
        public World World { get; set; }
        private Filter shipFilter;
        private readonly ShipConfig shipConfig;

        public ShipThrustSystem(ShipConfig shipConfig)
        {
            this.shipConfig = shipConfig;
        }

        public void OnAwake()
        {
            shipFilter = World.Filter
                .With<ShipTag>()
                .With<InputComponent>()
                .With<RotationComponent>()
                .With<VelocityComponent>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in shipFilter)
            {
                ref var input = ref entity.GetComponent<InputComponent>();
                ref var rot = ref entity.GetComponent<RotationComponent>();
                ref var vel = ref entity.GetComponent<VelocityComponent>();

                if (input.thrust > 0f)
                {
                    // Calculate thrust vector (assuming 0 degrees points straight UP / (0,1))
                    float angleRad = rot.angle * Mathf.Deg2Rad;
                    Vector2 thrustDir = new Vector2(-Mathf.Sin(angleRad), Mathf.Cos(angleRad));
                    
                    vel.value += thrustDir * input.thrust * shipConfig.thrustPower * deltaTime;
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
