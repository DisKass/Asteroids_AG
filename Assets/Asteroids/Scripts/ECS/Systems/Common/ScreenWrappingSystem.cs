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
            float margin = 0.8f; // Off-screen threshold before wrapping

            float limitX = halfWidth + margin;
            float limitY = halfHeight + margin;

            foreach (var entity in wrappingFilter)
            {
                ref var position = ref entity.GetComponent<PositionComponent>();

                if (position.value.x > limitX)
                {
                    position.value.x = -limitX;
                }
                else if (position.value.x < -limitX)
                {
                    position.value.x = limitX;
                }

                if (position.value.y > limitY)
                {
                    position.value.y = -limitY;
                }
                else if (position.value.y < -limitY)
                {
                    position.value.y = limitY;
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
