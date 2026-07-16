using Scellecs.Morpeh;
using Asteroids.ViewModels;

namespace Asteroids.ECS
{
    public class GameFlowSystem : ISystem
    {
        public World World { get; set; }
        private Filter globalInputFilter;
        private readonly GameplayViewModel viewModel;

        public GameFlowSystem(GameplayViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public void OnAwake()
        {
            globalInputFilter = World.Filter.With<GlobalInputComponent>().Build();
        }

        public void OnUpdate(float deltaTime)
        {
            if (viewModel.IsGameOver.Value)
            {
                foreach (var inputEntity in globalInputFilter)
                {
                    ref var globalInput = ref inputEntity.GetComponent<GlobalInputComponent>();
                    if (globalInput.firePressedThisFrame)
                    {
                        viewModel.RestartGameCommand.Execute();
                    }
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
