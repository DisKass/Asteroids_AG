using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    public class AudioSystem : ISystem
    {
        public World World { get; set; }
        private Filter audioEventFilter;
        private readonly IAudioService audioService;

        public AudioSystem(IAudioService audioService)
        {
            this.audioService = audioService;
        }

        public void OnAwake()
        {
            audioEventFilter = World.Filter.With<AudioEventComponent>().Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in audioEventFilter)
            {
                ref var audioEvent = ref entity.GetComponent<AudioEventComponent>();
                
                if (audioService != null)
                {
                    audioService.PlaySound(audioEvent.eventType);
                }
                
                entity.Dispose();
            }
        }

        public void Dispose()
        {
        }
    }
}
