using UnityEngine;

namespace Game.Player
{
    public class PlayerInputs : MonoBehaviour
    {
        public Vector2 MoveDirection => _inputActions.Player.Move.ReadValue<Vector2>();
        public Vector2 MouseDirection => _inputActions.Player.Look.ReadValue<Vector2>();

        public bool JumpPressed => _inputActions.Player.Jump.WasPressedThisFrame();

        public bool GrabPressed => _inputActions.Player.Grab.WasPressedThisFrame();
        public bool DropPressed => _inputActions.Player.Drop.WasPressedThisFrame();

        public bool LockCameraHeld => _inputActions.Player.LockCamera.IsPressed();

        private InputSystem_Actions _inputActions;

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Disable();
        }
    }
}

