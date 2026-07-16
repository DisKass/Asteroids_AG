using UnityEngine;

namespace Asteroids.ECS
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Asteroids/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Asteroid Spawning")]
        public int initialAsteroidsCount = 4;
        public float minAsteroidSpeed = 1f;
        public float maxAsteroidSpeed = 2.5f;
        public float timeBetweenWaves = 2.0f;
        public int waveAsteroidIncrease = 1;

        [Header("Asteroid Prefabs")]
        public GameObject largeAsteroidPrefab;
        public GameObject mediumAsteroidPrefab;
        public GameObject smallAsteroidPrefab;

        [Header("Collision Settings")]
        public float largeAsteroidRadius = 1.0f;
        public float mediumAsteroidRadius = 0.5f;
        public float smallAsteroidRadius = 0.25f;

        [Header("Scoring")]
        public int largeAsteroidPoints = 20;
        public int mediumAsteroidPoints = 50;
        public int smallAsteroidPoints = 100;
    }
}
