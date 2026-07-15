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
            
            // Mark for pooling
            entity.AddComponent<PooledObjectComponent>().pool = pool;
        }

        public void OnUpdate(float deltaTime)
        {
        }

        public void Dispose()
        {
        }
    }
}
