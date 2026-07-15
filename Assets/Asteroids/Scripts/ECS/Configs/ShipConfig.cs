using UnityEngine;

namespace Asteroids.ECS
{
    [CreateAssetMenu(fileName = "ShipConfig", menuName = "Asteroids/ShipConfig")]
    public class ShipConfig : ScriptableObject
    {
        [Header("Movement Settings")]
        public float thrustPower = 10f;
        public float rotationSpeed = 180f;

        [Header("Weapon Settings")]
        public float fireRate = 2f; // Shots per second
        public float bulletSpeed = 15f;
        public float bulletLifetime = 2f;
        public GameObject bulletPrefab;

        [Header("Defense Settings")]
        public float invulnerabilityTime = 2f; // Invulnerability duration on spawn/respawn
        public float shipRadius = 0.4f;

        public float bulletRadius = 0.1f;

        [Header("Visual Settings")]
        public GameObject prefab;
    }
}
