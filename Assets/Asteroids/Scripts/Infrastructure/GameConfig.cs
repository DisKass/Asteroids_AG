using UnityEngine;

namespace Asteroids.Infrastructure
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Asteroids/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Asteroid Spawning")]
        public int initialAsteroidsCount = 4;
        public float minAsteroidSpeed = 1f;
        public float maxAsteroidSpeed = 2.5f;

        [Header("Asteroid Prefabs")]
        public GameObject largeAsteroidPrefab;
        public GameObject mediumAsteroidPrefab;
        public GameObject smallAsteroidPrefab;
    }
}
