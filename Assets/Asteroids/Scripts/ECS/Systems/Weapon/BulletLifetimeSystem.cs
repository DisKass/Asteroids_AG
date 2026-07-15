using Scellecs.Morpeh;

namespace Asteroids.ECS
{
    public class BulletLifetimeSystem : ISystem
    {
        public World World { get; set; }
        private Filter bulletFilter;

        public void OnAwake()
        {
            bulletFilter = World.Filter
                .With<BulletComponent>()
                .Without<DestroyTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in bulletFilter)
            {
                ref var bullet = ref entity.GetComponent<BulletComponent>();
                bullet.lifetimeRemaining -= deltaTime;

                if (bullet.lifetimeRemaining <= 0)
                {
                    entity.AddComponent<DestroyTag>();
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
