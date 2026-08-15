using UnityEngine;

namespace Game.Player
{
    public class CameraController : MonoBehaviour
    {
        [Tooltip("Controla velocidad de la cámara")]
        [Range(0, 0.5f)][SerializeField] private float _mouseSensitivity = 0.15f;

        [Tooltip("Controla que tan arriba puede mirar el jugador")]
        [SerializeField] float _minXRotation = -90f;
        [Tooltip("Controla que tan abajo puede mirar el jugador")]
        [SerializeField] float _maxXRotation = 80f;

        private Camera _camera;
        public Camera Camera => _camera;

        private float _xRotation = 0f;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            _camera = Camera.main;
        }

        public void RotateCamera(Vector2 mouseDir)
        {
            float mouseX = mouseDir.x;
            float mouseY = mouseDir.y;

            mouseX *= _mouseSensitivity;
            mouseY *= _mouseSensitivity;

            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, _minXRotation, _maxXRotation);

            _camera.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

            this.transform.Rotate(Vector3.up * mouseX);
        }
    }
}

