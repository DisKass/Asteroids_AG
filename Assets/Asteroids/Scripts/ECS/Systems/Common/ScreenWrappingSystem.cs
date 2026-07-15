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
                ref var pos = ref entity.GetComponent<PositionComponent>();

                if (pos.value.x > limitX)
                {
                    pos.value.x = -limitX;
                }
                else if (pos.value.x < -limitX)
                {
                    pos.value.x = limitX;
                }

                if (pos.value.y > limitY)
                {
                    pos.value.y = -limitY;
                }
                else if (pos.value.y < -limitY)
                {
                    pos.value.y = limitY;
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
