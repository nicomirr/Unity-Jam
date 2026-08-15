using UnityEngine;

namespace Game.Objects
{
    public class Pickable : MonoBehaviour
    {       
        private Rigidbody _rb;
        private Collider _collider; 


        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }

        public void Grab(Transform holdPoint)
        {            
            _rb.isKinematic = true;
            _rb.useGravity = false;
            _collider.enabled = false;

            this.transform.SetParent(holdPoint);
            this.transform.localPosition = Vector3.zero;
            this.transform.localRotation = Quaternion.identity;
        }

        public void Drop()
        {
            this.transform.parent = null;
            _rb.isKinematic = false;
            _collider.enabled = true;
            _rb.useGravity = true;
        }

        public void Rotate(Vector2 mouseDir, Transform playerCamera, float rotationSensitivity)
        {
            float horizontal = mouseDir.x * rotationSensitivity;
            float vertical = mouseDir.y * rotationSensitivity;

            transform.Rotate(playerCamera.up, -horizontal, Space.World); 
            transform.Rotate(playerCamera.right, vertical, Space.World); 
        }
    }
}


