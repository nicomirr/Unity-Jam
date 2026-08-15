using System;
using UnityEngine;

namespace Game.Player
{
    [RequireComponent(typeof(PlayerInputs))]
    [RequireComponent(typeof(CameraController))]
    [RequireComponent(typeof(PlayerMover))]

    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerPicker _playerPicker;
        
        private PlayerInputs _playerInputs;
        private CameraController _cameraController;
        private PlayerMover _playerMover;

        private bool _jumpRequested;

        private void Awake()
        {
            _playerInputs = GetComponent<PlayerInputs>();
            _cameraController = GetComponent<CameraController>();
            _playerMover = GetComponent<PlayerMover>();
        }

        private void FixedUpdate()
        {
            HandleMovement();
            HandleJump();           
        }

        private void Update()
        {            
            HandleCameraMovement();

            HandleJumpInput();
            HandleGrab();
            HandleDrop();
            HandlePickableRotation();
        }       

        private void HandleMovement()
        {
            _playerMover.Move(_playerInputs.MoveDirection, _cameraController.Camera.transform);
        }

        private void HandleJump()
        {
            if (!_jumpRequested) return;

            _jumpRequested = false;
            _playerMover.TryJump();
        }

        private void HandleJumpInput()
        {
            if (_playerInputs.JumpPressed)
                _jumpRequested = true;
        }

        private void HandleGrab()
        {
            if (!_playerInputs.GrabPressed) return;

            _playerPicker.TryGrabPickable();
        }

        private void HandleDrop()
        {
            if (!_playerInputs.DropPressed) return;

            _playerPicker.TryDropPickable();
        }         
        
        private void HandlePickableRotation()
        {
            if (!_playerInputs.LockCameraHeld) return;

            _playerPicker.TryRotatePickable(_playerInputs.MouseDirection, _cameraController.Camera.transform);
        }

        private void HandleCameraMovement()
        {
            if(_playerInputs.LockCameraHeld) return;

            _cameraController.RotateCamera(_playerInputs.MouseDirection);
        }
    }
}
