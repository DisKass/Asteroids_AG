using Scellecs.Morpeh;
using Asteroids.ECS;
using Asteroids.Views;
using Asteroids.ViewModels;
using UnityEngine;
using UniRx;

namespace Asteroids.Infrastructure
{
    public class GameInitializer : MonoBehaviour
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private ShipConfig shipConfig;
        [SerializeField] private Asteroids.Views.UI.GameplayHUDView hudView;
        [SerializeField] private AudioManager audioManager;
        
        private World world;
        private SystemsGroup systemsGroup;
        private GameplayViewModel gameplayViewModel;

        private void Start()
        {
            // Initialize Morpeh World reference (Default is created automatically by Unity integration)
            world = World.Default;
            
            // Initialize ViewModel and UI
            gameplayViewModel = new GameplayViewModel();
            if (hudView != null)
            {
                hudView.Bind(gameplayViewModel);
            }

            // Handle Restart Event
            gameplayViewModel.RestartGameCommand.Subscribe(_ => 
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }).AddTo(this);
            
            // Create a SystemsGroup to execute systems
            systemsGroup = world.CreateSystemsGroup();
            
            // Register systems
            systemsGroup.AddSystem(new ShipSpawnSystem(shipConfig));
            systemsGroup.AddSystem(new AsteroidSpawnSystem(gameConfig));
            systemsGroup.AddSystem(new ViewBindingSystem());
            systemsGroup.AddSystem(new ShipInputSystem(shipConfig));
            systemsGroup.AddSystem(new ShipThrustSystem(shipConfig));
            systemsGroup.AddSystem(new ShipWeaponSystem(shipConfig));
            systemsGroup.AddSystem(new MovementSystem());
            systemsGroup.AddSystem(new ScreenWrappingSystem());
            systemsGroup.AddSystem(new AsteroidCollisionSystem(gameConfig));
            systemsGroup.AddSystem(new BulletLifetimeSystem());
            systemsGroup.AddSystem(new ScoreSystem(gameplayViewModel));
            systemsGroup.AddSystem(new GameLifeSystem(gameplayViewModel, shipConfig));
            systemsGroup.AddSystem(new GameFlowSystem(gameplayViewModel));
            systemsGroup.AddSystem(new AudioSystem(audioManager));
            systemsGroup.AddSystem(new DirectViewSyncSystem());
            systemsGroup.AddSystem(new EntityCleanupSystem());
            
            // Register the systems group in the World
            world.AddSystemsGroup(order: 0, systemsGroup);
            
            Debug.Log("Morpeh ECS bootstrapped successfully.");
        }

        private void OnDestroy()
        {
            // Clean up to prevent leaks in Editor / when scene reloads
            if (world != null)
            {
                if (systemsGroup != null)
                {
                    world.RemoveSystemsGroup(systemsGroup);
                    systemsGroup.Dispose();
                }

                // Clean up all entities to prevent "phantom" entities when the scene reloads
                var allEntities = world.Filter.Build();
                foreach (var entity in allEntities)
                {
                    world.RemoveEntity(entity);
                }
                world.Commit();
            }
        }
    }
}
