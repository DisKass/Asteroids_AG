using Scellecs.Morpeh;
using Asteroids.ECS;
using Asteroids.Views;
using UnityEngine;

namespace Asteroids.Infrastructure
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
            var shipView = shipInstance.GetComponent<ShipView>();
            if (shipView == null)
            {
                Debug.LogError("ShipView component is missing on the Ship Prefab!");
                return;
            }

            // Create ECS entity for the player ship
            var entity = World.CreateEntity();
            
            // Add components to the entity
            ref var pos = ref entity.AddComponent<PositionComponent>();
            pos.value = Vector2.zero; // Start at center of the screen

            ref var rot = ref entity.AddComponent<RotationComponent>();
            rot.angle = 0f;

            ref var vel = ref entity.AddComponent<VelocityComponent>();
            vel.value = Vector2.zero;

            entity.AddComponent<ShipTag>();
            entity.AddComponent<ScreenWrapTag>();

            ref var transformRef = ref entity.AddComponent<TransformRefComponent>();
            transformRef.value = shipInstance.transform;

            entity.AddComponent<InputComponent>();

            ref var gun = ref entity.AddComponent<GunComponent>();
            gun.fireCooldown = shipConfig.fireRate > 0f ? 1f / shipConfig.fireRate : 0.5f;
            gun.cooldownTimer = 0f;

            ref var invul = ref entity.AddComponent<InvulnerabilityComponent>();
            invul.duration = shipConfig.invulnerabilityTime;
            invul.timer = shipConfig.invulnerabilityTime; // Start with active protection

            // Link the view to the entity
            shipView.Initialize(World, entity);
        }

        public void OnUpdate(float deltaTime)
        {
        }

        public void Dispose()
        {
        }
    }
}
