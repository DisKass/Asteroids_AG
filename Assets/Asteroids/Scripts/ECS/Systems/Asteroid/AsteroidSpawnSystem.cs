using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

namespace Asteroids.ECS
{
    public class AsteroidSpawnSystem : ISystem
    {
        public World World { get; set; }
        private readonly GameConfig gameConfig;
        private Camera mainCamera;
        
        private Dictionary<AsteroidSize, IObjectPool<GameObject>> asteroidPools;

        private Filter requestFilter;

        public AsteroidSpawnSystem(GameConfig gameConfig)
        {
            this.gameConfig = gameConfig;
        }

        public void OnAwake()
        {
            requestFilter = World.Filter.With<SpawnAsteroidRequest>().Build();
            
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

            // Initialize object pools for each asteroid size
            asteroidPools = new Dictionary<AsteroidSize, IObjectPool<GameObject>>
            {
                { AsteroidSize.Large, CreatePool(gameConfig.largeAsteroidPrefab) },
                { AsteroidSize.Medium, CreatePool(gameConfig.mediumAsteroidPrefab) },
                { AsteroidSize.Small, CreatePool(gameConfig.smallAsteroidPrefab) }
            };

            float screenHeight = mainCamera.orthographicSize * 2f;
            float screenWidth = screenHeight * mainCamera.aspect;
            float halfWidth = screenWidth / 2f;
            float halfHeight = screenHeight / 2f;

            for (int i = 0; i < gameConfig.initialAsteroidsCount; i++)
            {
                // Generate a random position away from the center (0,0) to not spawn on the player
                Vector2 spawnPosition;
                do
                {
                    spawnPosition = new Vector2(
                        Random.Range(-halfWidth, halfWidth),
                        Random.Range(-halfHeight, halfHeight)
                    );
                } while (spawnPosition.magnitude < 3f);

                SpawnAsteroid(spawnPosition, AsteroidSize.Large);
            }
        }

        private IObjectPool<GameObject> CreatePool(GameObject prefab)
        {
            if (prefab == null) return null;

            return new ObjectPool<GameObject>(
                createFunc: () => Object.Instantiate(prefab),
                actionOnGet: (obj) => obj.SetActive(true),
                actionOnRelease: (obj) => 
                {
                    obj.SetActive(false);
                },
                actionOnDestroy: (obj) => Object.Destroy(obj),
                collectionCheck: false,
                defaultCapacity: 10,
                maxSize: 50
            );
        }

        private void SpawnAsteroid(Vector2 position, AsteroidSize size)
        {
            if (!asteroidPools.TryGetValue(size, out var pool) || pool == null) return;

            // Instantiate/Get visual GameObject from pool
            var asteroidInstance = pool.Get();
            asteroidInstance.transform.position = position;
            asteroidInstance.transform.rotation = Quaternion.identity;

            // Create ECS entity
            var entity = World.CreateEntity();

            // Add components
            ref var positionComponent = ref entity.AddComponent<PositionComponent>();
            positionComponent.value = position;

            ref var rotation = ref entity.AddComponent<RotationComponent>();
            rotation.angle = Random.Range(0f, 360f);

            ref var velocity = ref entity.AddComponent<VelocityComponent>();
            // Generate random drift velocity vector
            float radians = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 driftDirection = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            float speed = Random.Range(gameConfig.minAsteroidSpeed, gameConfig.maxAsteroidSpeed);
            velocity.value = driftDirection * speed;

            ref var asteroid = ref entity.AddComponent<AsteroidComponent>();
            asteroid.size = size;

            float radius = size switch
            {
                AsteroidSize.Large => gameConfig.largeAsteroidRadius,
                AsteroidSize.Medium => gameConfig.mediumAsteroidRadius,
                AsteroidSize.Small => gameConfig.smallAsteroidRadius,
                _ => 1f
            };
            entity.AddComponent<CollisionRadiusComponent>().radius = radius;

            ref var transformRef = ref entity.AddComponent<TransformRefComponent>();
            transformRef.value = asteroidInstance.transform;

            entity.AddComponent<ScreenWrapTag>();
            
            // Mark for pooling
            entity.AddComponent<PooledObjectComponent>().pool = pool;
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in requestFilter)
            {
                ref var request = ref entity.GetComponent<SpawnAsteroidRequest>();
                SpawnAsteroid(request.position, request.size);
                entity.Dispose();
            }
        }

        public void Dispose()
        {
        }
    }
}
