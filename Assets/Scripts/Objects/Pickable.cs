using UnityEngine;

namespace Game.Objects
{
    public class Pickable : MonoBehaviour
    {
        [SerializeField] private PickableSettings _pickableSettings;

        private Rigidbody _rb;

        private bool _isHeld;

        private Transform _holdPoint;
        private Quaternion _targetRotation;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (!_isHeld) return;

            MoveToHoldPoint();
            RotateToTarget();
        }

        private void MoveToHoldPoint()
        {
            Vector3 positionDifference = _holdPoint.position - _rb.position;

            Vector3 acceleration = positionDifference * _pickableSettings.HoldStrength
                - _rb.linearVelocity * _pickableSettings.HoldDamping;

            acceleration = Vector3.ClampMagnitude(acceleration, _pickableSettings.MaxHoldAcceleration);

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

            Vector3 angularAcceleration = axis.normalized * angle * Mathf.Deg2Rad * _pickableSettings.RotationStrength
                - _rb.angularVelocity * _pickableSettings.RotationDamping;

            angularAcceleration = Vector3.ClampMagnitude(angularAcceleration, _pickableSettings.MaxAngularAcceleration);

            _rb.AddTorque(angularAcceleration, ForceMode.Acceleration);
        }

        public void Grab(Transform holdPoint)
        {
            _holdPoint = holdPoint;
            _isHeld = true;

            _rb.useGravity = false;

            _targetRotation = _rb.rotation;
        }

        public void Drop()
        {
            _isHeld = false;
            _holdPoint = null;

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