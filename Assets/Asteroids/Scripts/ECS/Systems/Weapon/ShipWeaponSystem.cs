using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Pool;

namespace Asteroids.ECS
{
    public class ShipWeaponSystem : ISystem
    {
        public World World { get; set; }
        private Filter shipFilter;
        private readonly ShipConfig shipConfig;
        private IObjectPool<GameObject> bulletPool;

        public ShipWeaponSystem(ShipConfig shipConfig)
        {
            this.shipConfig = shipConfig;
        }

        public void OnAwake()
        {
            shipFilter = World.Filter
                .With<ShipTag>()
                .With<InputComponent>()
                .With<PositionComponent>()
                .With<RotationComponent>()
                .With<GunComponent>()
                .Build();

            bulletPool = new ObjectPool<GameObject>(
                createFunc: () => Object.Instantiate(shipConfig.bulletPrefab),
                actionOnGet: (obj) => obj.SetActive(true),
                actionOnRelease: (obj) => 
                {
                    obj.SetActive(false);
                },
                actionOnDestroy: (obj) => Object.Destroy(obj),
                collectionCheck: false,
                defaultCapacity: 20,
                maxSize: 100
            );
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in shipFilter)
            {
                ref var input = ref entity.GetComponent<InputComponent>();
                ref var gun = ref entity.GetComponent<GunComponent>();
                ref var position = ref entity.GetComponent<PositionComponent>();
                ref var rotation = ref entity.GetComponent<RotationComponent>();

                // Cooldown logic
                if (gun.cooldownTimer > 0)
                {
                    gun.cooldownTimer -= deltaTime;
                }

                if (input.isShooting && gun.cooldownTimer <= 0f)
                {
                    gun.cooldownTimer = gun.fireCooldown;
                    SpawnBullet(position.value, rotation.angle);
                }
            }
        }

        private void SpawnBullet(Vector2 shipPosition, float shipAngle)
        {
            if (shipConfig.bulletPrefab == null)
            {
                Debug.LogWarning("Bullet prefab is missing from ShipConfig");
                return;
            }

            var bulletEntity = World.CreateEntity();
            bulletEntity.AddComponent<BulletComponent>().lifetimeRemaining = shipConfig.bulletLifetime;
            bulletEntity.AddComponent<PositionComponent>().value = shipPosition;
            bulletEntity.AddComponent<RotationComponent>().angle = shipAngle;
            bulletEntity.AddComponent<CollisionRadiusComponent>().radius = shipConfig.bulletRadius;

            // Calculate velocity based on rotation (0 degrees is UP)
            var radians = shipAngle * Mathf.Deg2Rad;
            var direction = new Vector2(-Mathf.Sin(radians), Mathf.Cos(radians));
            bulletEntity.AddComponent<VelocityComponent>().value = direction * shipConfig.bulletSpeed;

            // Trigger Shoot Audio
            var audioEntity = World.CreateEntity();
            audioEntity.AddComponent<AudioEventComponent>().eventType = AudioEventType.Shoot;

            // Instantiate/Get GameObject from pool and link it to the entity
            // Note: ViewBindingSystem will take over initialization since Deinitialize was called on release
            var bulletObj = bulletPool.Get();
            bulletObj.transform.position = shipPosition;
            bulletObj.transform.rotation = Quaternion.Euler(0, 0, shipAngle);
            
            bulletEntity.AddComponent<TransformRefComponent>().value = bulletObj.transform;
            bulletEntity.AddComponent<PooledObjectComponent>().pool = bulletPool;
        }

        public void Dispose()
        {
        }
    }
}
