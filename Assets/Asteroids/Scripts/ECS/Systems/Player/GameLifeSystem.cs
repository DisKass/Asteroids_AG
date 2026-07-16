using Scellecs.Morpeh;
using UnityEngine;
using Asteroids.ViewModels;

namespace Asteroids.ECS
{
    public class GameLifeSystem : ISystem
    {
        public World World { get; set; }
        private Filter respawnFilter;
        private readonly GameplayViewModel viewModel;
        private readonly ShipConfig shipConfig;

        public GameLifeSystem(GameplayViewModel viewModel, ShipConfig shipConfig)
        {
            this.viewModel = viewModel;
            this.shipConfig = shipConfig;
        }

        public void OnAwake()
        {
            respawnFilter = World.Filter.With<ShipTag>().With<RespawnTag>().Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in respawnFilter)
            {
                viewModel.Lives.Value--;

                if (viewModel.Lives.Value <= 0)
                {
                    viewModel.IsGameOver.Value = true;
                    entity.RemoveComponent<RespawnTag>();
                    entity.AddComponent<DestroyTag>();
                }
                else
                {
                    // Respawn the ship
                    entity.RemoveComponent<RespawnTag>();
                    
                    if (entity.Has<PositionComponent>())
                    {
                        entity.GetComponent<PositionComponent>().value = Vector2.zero;
                    }

                    if (entity.Has<VelocityComponent>())
                    {
                        entity.GetComponent<VelocityComponent>().value = Vector2.zero;
                    }

                    if (entity.Has<InvulnerabilityComponent>())
                    {
                        ref var invulnerability = ref entity.GetComponent<InvulnerabilityComponent>();
                        invulnerability.timer = shipConfig.invulnerabilityTime;
                    }
                    else
                    {
                        ref var invulnerability = ref entity.AddComponent<InvulnerabilityComponent>();
                        invulnerability.duration = shipConfig.invulnerabilityTime;
                        invulnerability.timer = shipConfig.invulnerabilityTime;
                    }
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
