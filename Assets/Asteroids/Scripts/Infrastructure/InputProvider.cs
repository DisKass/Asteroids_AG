using Scellecs.Morpeh;
using Asteroids.ECS;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Asteroids.Infrastructure
{
    [RequireComponent(typeof(PlayerInput))]
    public class InputProvider : MonoBehaviour
    {
        private PlayerInput playerInput;
        private InputAction moveAction;
        private InputAction fireAction;

        private World world;
        private Filter shipFilter;
        private Filter globalInputFilter;

        private void Start()
        {
            playerInput = GetComponent<PlayerInput>();
            if (playerInput != null)
            {
                moveAction = playerInput.actions.FindAction("Move");
                fireAction = playerInput.actions.FindAction("Fire");
            }
            else
            {
                Debug.LogError("PlayerInput component is missing on InputProvider GameObject!");
            }

            world = World.Default;
            
            // Filter to find the ship entity containing InputComponent
            shipFilter = world.Filter
                .With<ShipTag>()
                .With<InputComponent>()
                .Build();

            // Filter for global inputs
            globalInputFilter = world.Filter.With<GlobalInputComponent>().Build();

            // Create global input singleton if it doesn't exist yet
            if (globalInputFilter.GetLengthSlow() == 0)
            {
                world.CreateEntity().AddComponent<GlobalInputComponent>();
            }
        }

        private void Update()
        {
            float rotation = 0f;
            float thrust = 0f;
            bool isShooting = false;
            bool isFirePressedThisFrame = false;

            if (moveAction != null)
            {
                Vector2 moveValue = moveAction.ReadValue<Vector2>();
                rotation = moveValue.x;
                thrust = Mathf.Max(0f, moveValue.y); // Only forward thrust
            }

            if (fireAction != null)
            {
                isShooting = fireAction.IsPressed();
                isFirePressedThisFrame = fireAction.WasPressedThisFrame();
            }

            // Sync global inputs
            foreach (var entity in globalInputFilter)
            {
                ref var globalInput = ref entity.GetComponent<GlobalInputComponent>();
                globalInput.firePressedThisFrame = isFirePressedThisFrame;
            }

            // Sync inputs to the ECS ship entity
            foreach (var entity in shipFilter)
            {
                ref var input = ref entity.GetComponent<InputComponent>();
                input.rotation = rotation;
                input.thrust = thrust;
                input.isShooting = isShooting;
            }
        }
    }
}
