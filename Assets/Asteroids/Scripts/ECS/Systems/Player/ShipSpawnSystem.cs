using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class ShipSpawnSystem : ISystem
    {
        public World World { get; set; }
        private readonly ShipConfig shipConfig;

        public ShipSpawnSystem(ShipConfig shipConfig)
        {
            this.shipConfig = shipConfig;
        }

        public void OnAwake()
        {
            if (shipConfig == null || shipConfig.prefab == null)
            {
                Debug.LogError("ShipConfig or Ship Prefab is not assigned!");
                return;
            }

            // Instantiate visual ship GameObject
            var shipInstance = Object.Instantiate(shipConfig.prefab, Vector3.zero, Quaternion.identity);

            // Create ECS entity for the player ship
            var entity = World.CreateEntity();
            
            // Add components to the entity
            ref var position = ref entity.AddComponent<PositionComponent>();
            position.value = Vector2.zero; // Start at center of the screen

            ref var rotation = ref entity.AddComponent<RotationComponent>();
            rotation.angle = 0f;

            ref var velocity = ref entity.AddComponent<VelocityComponent>();
            velocity.value = Vector2.zero;

            entity.AddComponent<ShipTag>();
            entity.AddComponent<ScreenWrapTag>();
            entity.AddComponent<CollisionRadiusComponent>().radius = shipConfig.shipRadius;

            ref var transformRef = ref entity.AddComponent<TransformRefComponent>();
            transformRef.value = shipInstance.transform;

            entity.AddComponent<InputComponent>();

            ref var gun = ref entity.AddComponent<GunComponent>();
            gun.fireCooldown = shipConfig.fireRate > 0f ? 1f / shipConfig.fireRate : 0.5f;
            gun.cooldownTimer = 0f;

            ref var invulnerability = ref entity.AddComponent<InvulnerabilityComponent>();
            invulnerability.duration = shipConfig.invulnerabilityTime;
            invulnerability.timer = shipConfig.invulnerabilityTime; // Start with active protection
        }

        public void OnUpdate(float deltaTime)
        {
        }

        public void Dispose()
        {
        }
    }
}
