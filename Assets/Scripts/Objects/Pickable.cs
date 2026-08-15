using UnityEngine;

namespace Game.Objects
{
    public class Pickable : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _holdStrength = 35f;
        [SerializeField] private float _holdDamping = 10f;
        [SerializeField] private float _maxHoldAcceleration = 50f;

        [Header("Rotation")]
        [SerializeField] private float _rotationStrength = 25f;
        [SerializeField] private float _rotationDamping = 8f;
        [SerializeField] private float _maxAngularAcceleration = 30f;

        private Rigidbody _rb;

        private bool _isHeld;

        private Quaternion _targetRotation;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        public void UpdateHeldPhysics(Vector3 targetPosition)
        {
            if (!_isHeld) return;

            MoveToHoldPoint(targetPosition);
            RotateToTarget();
        }

        private void MoveToHoldPoint(Vector3 targetPosition)
        {
            Vector3 positionDifference =
                targetPosition - _rb.position;

            Vector3 acceleration =
                positionDifference * _holdStrength
                -_rb.linearVelocity * _holdDamping;

            acceleration = Vector3.ClampMagnitude(acceleration, _maxHoldAcceleration);

            _rb.AddForce(acceleration, ForceMode.Acceleration);
        }

        private void RotateToTarget()
        {
            Quaternion rotationDifference = _targetRotation * Quaternion.Inverse(_rb.rotation);

            rotationDifference.ToAngleAxis(out float angle, out Vector3 axis);

            if (angle > 180f)            
                angle -= 360f;
            
            if (axis.sqrMagnitude == 0f)
                return;

            Vector3 angularAcceleration = axis.normalized * angle * Mathf.Deg2Rad * _rotationStrength
                - _rb.angularVelocity * _rotationDamping;

            angularAcceleration = Vector3.ClampMagnitude(angularAcceleration, _maxAngularAcceleration);

            _rb.AddTorque(angularAcceleration, ForceMode.Acceleration);
        }

        public void Grab()
        {
            _isHeld = true;
            _rb.useGravity = false;
            _targetRotation = _rb.rotation;
        }

        public void Drop()
        {
            _isHeld = false;
            _rb.useGravity = true;
        }

        public void Rotate(Vector2 mouseDir, Transform playerCamera, float rotationSensitivity)
        {
            float horizontal = mouseDir.x * rotationSensitivity;

            float vertical = mouseDir.y * rotationSensitivity;

            Quaternion horizontalRotation = Quaternion.AngleAxis(-horizontal, playerCamera.up);

            Quaternion verticalRotation = Quaternion.AngleAxis(vertical, playerCamera.right);

            _targetRotation = verticalRotation * horizontalRotation * _targetRotation;
        }
    }
}