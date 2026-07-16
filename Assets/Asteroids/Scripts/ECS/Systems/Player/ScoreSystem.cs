using Scellecs.Morpeh;
using Asteroids.ViewModels;

namespace Asteroids.ECS
{
    public class ScoreSystem : ISystem
    {
        public World World { get; set; }
        private Filter scoreEventFilter;
        private readonly GameplayViewModel viewModel;

        public ScoreSystem(GameplayViewModel viewModel)
        {
            this.viewModel = viewModel;
        }

        public void OnAwake()
        {
            scoreEventFilter = World.Filter.With<ScoreEvent>().Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in scoreEventFilter)
            {
                ref var scoreEvent = ref entity.GetComponent<ScoreEvent>();
                viewModel.Score.Value += scoreEvent.points;
                entity.Dispose();
            }
        }

        public void Dispose()
        {
        }
    }
}
