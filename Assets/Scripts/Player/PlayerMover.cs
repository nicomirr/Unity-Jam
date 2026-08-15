using UnityEngine;

namespace Game.Player
{
    public class PlayerMover : MonoBehaviour
    {
        [Header("Salto")]
        [SerializeField] private LayerMask _groundMask;
        [SerializeField] private Transform _groundCheck;

        [Tooltip("Controla que tan cerca del suelo tiene que estar para volver a saltar")]
        [SerializeField][Range(0.05f, 0.5f)] private float _maxRayDistance = 0.15f;

        [SerializeField] private float _jumpForce = 10;

        [Header("Movimiento")]
        [SerializeField] private float _movementSpeed = 5f;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void Move(Vector2 direction, Transform view)
        {
            Vector3 forward = view.forward;
            Vector3 right = view.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            Vector3 dir = right * direction.x + forward * direction.y;
            dir = dir.normalized;

            _rb.linearVelocity = new Vector3(dir.x * _movementSpeed, _rb.linearVelocity.y, dir.z * _movementSpeed);
        }

        public void TryJump()
        {
            RaycastHit hit;
            bool isGrounded = Physics.Raycast(_groundCheck.position, Vector3.down, out hit, _maxRayDistance, _groundMask);

            if (!isGrounded) return;

            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }
        
    }
}

