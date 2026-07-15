using Scellecs.Morpeh;
using Asteroids.ECS;
using Asteroids.Views;
using UnityEngine;

namespace Asteroids.Infrastructure
{
    public class AsteroidSpawnSystem : ISystem
    {
        public World World { get; set; }
        private readonly GameConfig gameConfig;
        private Camera mainCamera;

        public AsteroidSpawnSystem(GameConfig gameConfig)
        {
            this.gameConfig = gameConfig;
        }

        public void OnAwake()
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("Main Camera is missing! Cannot spawn asteroids.");
                return;
            }

            if (gameConfig == null || gameConfig.largeAsteroidPrefab == null)
            {
                Debug.LogError("GameConfig or Large Asteroid Prefab is missing!");
                return;
            }

            float screenHeight = mainCamera.orthographicSize * 2f;
            float screenWidth = screenHeight * mainCamera.aspect;
            float halfWidth = screenWidth / 2f;
            float halfHeight = screenHeight / 2f;

            for (int i = 0; i < gameConfig.initialAsteroidsCount; i++)
            {
                // Generate a random position away from the center (0,0) to not spawn on the player
                Vector2 spawnPos;
                do
                {
                    spawnPos = new Vector2(
                        Random.Range(-halfWidth, halfWidth),
                        Random.Range(-halfHeight, halfHeight)
                    );
                } while (spawnPos.magnitude < 3f);

                SpawnAsteroid(spawnPos, AsteroidSize.Large);
            }
        }

        private void SpawnAsteroid(Vector2 position, AsteroidSize size)
        {
            GameObject prefab = size switch
            {
                AsteroidSize.Large => gameConfig.largeAsteroidPrefab,
                AsteroidSize.Medium => gameConfig.mediumAsteroidPrefab,
                AsteroidSize.Small => gameConfig.smallAsteroidPrefab,
                _ => null
            };

            if (prefab == null) return;

            // Instantiate visual GameObject
            var asteroidInstance = Object.Instantiate(prefab, position, Quaternion.identity);
            var asteroidView = asteroidInstance.GetComponent<AsteroidView>();
            if (asteroidView == null)
            {
                Debug.LogError("AsteroidView component is missing on the Asteroid Prefab!");
                return;
            }

            // Create ECS entity
            var entity = World.CreateEntity();

            // Add components
            ref var pos = ref entity.AddComponent<PositionComponent>();
            pos.value = position;

            ref var rot = ref entity.AddComponent<RotationComponent>();
            rot.angle = Random.Range(0f, 360f);

            ref var vel = ref entity.AddComponent<VelocityComponent>();
            // Generate random drift velocity vector
            float angleRad = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 driftDirection = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            float speed = Random.Range(gameConfig.minAsteroidSpeed, gameConfig.maxAsteroidSpeed);
            vel.value = driftDirection * speed;

            ref var ast = ref entity.AddComponent<AsteroidComponent>();
            ast.size = size;

            ref var transformRef = ref entity.AddComponent<TransformRefComponent>();
            transformRef.value = asteroidInstance.transform;

            entity.AddComponent<ScreenWrapTag>();

            // Link view to entity
            asteroidView.Initialize(World, entity);
        }

        public void OnUpdate(float deltaTime)
        {
        }

        public void Dispose()
        {
        }
    }
}
