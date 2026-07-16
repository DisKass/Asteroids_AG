using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class AsteroidCollisionSystem : ISystem
    {
        public World World { get; set; }
        private Filter bulletFilter;
        private Filter asteroidFilter;
        private Filter shipFilter;
        private readonly GameConfig gameConfig;

        public AsteroidCollisionSystem(GameConfig gameConfig)
        {
            this.gameConfig = gameConfig;
        }

        private Camera mainCamera;

        public void OnAwake()
        {
            mainCamera = Camera.main;

            bulletFilter = World.Filter
                .With<BulletComponent>()
                .With<PositionComponent>()
                .With<CollisionRadiusComponent>()
                .Without<DestroyTag>()
                .Build();

            asteroidFilter = World.Filter
                .With<AsteroidComponent>()
                .With<PositionComponent>()
                .With<CollisionRadiusComponent>()
                .Without<DestroyTag>()
                .Build();

            shipFilter = World.Filter
                .With<ShipTag>()
                .With<PositionComponent>()
                .With<CollisionRadiusComponent>()
                .Without<DestroyTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return;
            }

            float screenHeight;
            if (mainCamera.orthographic)
            {
                screenHeight = mainCamera.orthographicSize * 2f;
            }
            else
            {
                float distance = Mathf.Abs(mainCamera.transform.position.z);
                screenHeight = 2.0f * distance * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            }
            float screenWidth = screenHeight * mainCamera.aspect;

            // Check Bullet vs Asteroid collisions
            foreach (var bulletEntity in bulletFilter)
            {
                ref var bulletPos = ref bulletEntity.GetComponent<PositionComponent>();
                ref var bulletCol = ref bulletEntity.GetComponent<CollisionRadiusComponent>();

                foreach (var asteroidEntity in asteroidFilter)
                {
                    ref var asteroidPos = ref asteroidEntity.GetComponent<PositionComponent>();
                    ref var asteroidCol = ref asteroidEntity.GetComponent<CollisionRadiusComponent>();

                    float sqrDistance = GetWrappedSqrDistance(bulletPos.value, asteroidPos.value, screenWidth, screenHeight);
                    float minDistance = bulletCol.radius + asteroidCol.radius;

                    if (sqrDistance <= minDistance * minDistance)
                    {
                        // Collision detected!
                        if (!bulletEntity.Has<DestroyTag>())
                            bulletEntity.AddComponent<DestroyTag>();
                        
                        if (!asteroidEntity.Has<DestroyTag>())
                        {
                            asteroidEntity.AddComponent<DestroyTag>();

                            ref var asteroid = ref asteroidEntity.GetComponent<AsteroidComponent>();
                            SplitAsteroid(asteroid.size, asteroidPos.value);

                            // Trigger Asteroid Explosion Audio
                            var explodeAudioEntity = World.CreateEntity();
                            explodeAudioEntity.AddComponent<AudioEventComponent>().eventType = AudioEventType.AsteroidExplosion;

                            // Generate score event
                            int points = asteroid.size switch
                            {
                                AsteroidSize.Large => gameConfig.largeAsteroidPoints,
                                AsteroidSize.Medium => gameConfig.mediumAsteroidPoints,
                                AsteroidSize.Small => gameConfig.smallAsteroidPoints,
                                _ => 0
                            };
                            var scoreEntity = World.CreateEntity();
                            scoreEntity.AddComponent<ScoreEvent>().points = points;
                        }
                        
                        // Bullet is destroyed, break out of asteroid loop for this bullet
                        break;
                    }
                }
            }

            // Check Ship vs Asteroid collisions
            foreach (var shipEntity in shipFilter)
            {
                // Check if ship is invulnerable
                if (shipEntity.Has<InvulnerabilityComponent>())
                {
                    ref var invulnerability = ref shipEntity.GetComponent<InvulnerabilityComponent>();
                    if (invulnerability.timer > 0f)
                    {
                        invulnerability.timer -= deltaTime;
                        if (invulnerability.timer > 0f)
                        {
                            continue; // Skip collision if invulnerable
                        }
                    }
                }

                ref var shipPos = ref shipEntity.GetComponent<PositionComponent>();
                ref var shipCol = ref shipEntity.GetComponent<CollisionRadiusComponent>();

                foreach (var asteroidEntity in asteroidFilter)
                {
                    ref var asteroidPos = ref asteroidEntity.GetComponent<PositionComponent>();
                    ref var asteroidCol = ref asteroidEntity.GetComponent<CollisionRadiusComponent>();

                    float sqrDistance = GetWrappedSqrDistance(shipPos.value, asteroidPos.value, screenWidth, screenHeight);
                    float minDistance = shipCol.radius + asteroidCol.radius;

                    if (sqrDistance <= minDistance * minDistance)
                    {
                        // Ship hit by asteroid!
                        if (!shipEntity.Has<RespawnTag>())
                        {
                            shipEntity.AddComponent<RespawnTag>();

                            // Trigger Ship Explosion Audio
                            var explodeAudioEntity = World.CreateEntity();
                            explodeAudioEntity.AddComponent<AudioEventComponent>().eventType = AudioEventType.ShipExplosion;
                        }

                        break;
                    }
                }
            }
        }

        private float GetWrappedSqrDistance(Vector2 pos1, Vector2 pos2, float screenWidth, float screenHeight)
        {
            float dx = Mathf.Abs(pos1.x - pos2.x);
            float dy = Mathf.Abs(pos1.y - pos2.y);

            if (dx > screenWidth / 2f)
            {
                dx = screenWidth - dx;
            }

            if (dy > screenHeight / 2f)
            {
                dy = screenHeight - dy;
            }

            return dx * dx + dy * dy;
        }

        private void SplitAsteroid(AsteroidSize size, Vector2 position)
        {
            AsteroidSize newSize;
            switch (size)
            {
                case AsteroidSize.Large:
                    newSize = AsteroidSize.Medium;
                    break;
                case AsteroidSize.Medium:
                    newSize = AsteroidSize.Small;
                    break;
                default:
                    return; // Small asteroids just get destroyed
            }

            // Spawn 2 smaller asteroids
            for (int i = 0; i < 2; i++)
            {
                var reqEntity = World.CreateEntity();
                ref var request = ref reqEntity.AddComponent<SpawnAsteroidRequest>();
                request.size = newSize;
                // Add a small offset so they don't spawn exactly on top of each other
                Vector2 offset = Random.insideUnitCircle * 0.2f;
                request.position = position + offset;
            }
        }

        public void Dispose()
        {
        }
    }
}
