using Scellecs.Morpeh;
using UnityEngine;

namespace Asteroids.ECS
{
    public class ScreenWrappingSystem : ISystem
    {
        public World World { get; set; }
        private Filter wrappingFilter;
        private Camera mainCamera;

        public void OnAwake()
        {
            mainCamera = Camera.main;
            wrappingFilter = World.Filter
                .With<PositionComponent>()
                .With<ScreenWrapTag>()
                .Build();
        }

        public void OnUpdate(float deltaTime)
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return;
            }

            float screenHeight = mainCamera.orthographicSize * 2f;
            float screenWidth = screenHeight * mainCamera.aspect;
            float halfWidth = screenWidth / 2f;
            float halfHeight = screenHeight / 2f;

            // Using exactly half dimensions for seamless wrapping with ghosts
            float limitX = halfWidth;
            float limitY = halfHeight;

            foreach (var entity in wrappingFilter)
            {
                ref var position = ref entity.GetComponent<PositionComponent>();

                if (position.value.x > limitX)
                {
                    position.value.x -= screenWidth;
                }
                else if (position.value.x < -limitX)
                {
                    position.value.x += screenWidth;
                }

                if (position.value.y > limitY)
                {
                    position.value.y -= screenHeight;
                }
                else if (position.value.y < -limitY)
                {
                    position.value.y += screenHeight;
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
