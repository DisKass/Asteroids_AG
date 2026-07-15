using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.Infrastructure
{
    public class GameInitializer : MonoBehaviour
    {
        [SerializeField] private GameConfig gameConfig;
        
        private World world;
        private SystemsGroup systemsGroup;

        private void Start()
        {
            // Initialize Morpeh World reference (Default is created automatically by Unity integration)
            world = World.Default;
            
            // Create a SystemsGroup to execute systems
            systemsGroup = world.CreateSystemsGroup();
            
            // Register the systems group in the World
            world.AddSystemsGroup(order: 0, systemsGroup);
            
            Debug.Log("Morpeh ECS bootstrapped successfully.");
        }

        private void OnDestroy()
        {
            // Clean up to prevent leaks in Editor / when scene reloads
            if (world != null && systemsGroup != null)
            {
                world.RemoveSystemsGroup(systemsGroup);
            }
        }
    }
}
