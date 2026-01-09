namespace Runtime.Input
{
    using System;
    using System.Collections.Generic;
    using InputInfrastructure;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using VContainer.Unity;

    public sealed class InputService : InputSystemActions.IPlayerActions, IInputService, IStartable
    {
        private InputSystemActions _inputActions = new();
        private List<IInputReceiver> _inputReceivers = new();

        public event Action<float> OnVerticalAxisEvent;
        public event Action<float> OnHorizontalAxisEvent;

        public event Action<Vector2> OnMoveEvent;
        
        public void Start()
        {
            Enable();
        }

        public void Enable()
        {
            _inputActions.Player.AddCallbacks(this);
            _inputActions.Player.Enable();
        }

        public void Disable()
        {
            _inputActions.Player.RemoveCallbacks(this);
            _inputActions.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            foreach (var r in _inputReceivers)
            {
                r.OnMove(context.ReadValue<Vector2>());
            }
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            foreach (var r in _inputReceivers)
            {
                r.OnInteract();
            }
        }

        public void OnVerticalAxis(InputAction.CallbackContext context)
        {
            foreach (var r in _inputReceivers)
            {
                r.OnVerticalAxis(context.ReadValue<float>());
            }
        }

        public void OnHorizontalAxis(InputAction.CallbackContext context)
        {
            foreach (var r in _inputReceivers)
            {
                r.OnHorizontalAxis(context.ReadValue<float>());
            }
        }

        public void SubscribeReceiver(IInputReceiver receiver)
        {
            _inputReceivers.Add(receiver);
        }
    }
}