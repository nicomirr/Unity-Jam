using Game.Objects;
using UnityEngine;

public class PlayerPicker : MonoBehaviour
{
    [Range(0, 0.65f)] [SerializeField] private float _rotationSensitivity = 0.2f;

    [SerializeField] private Transform _pickableHolder;

    private Pickable _currentNearestPickable;
    private Pickable _currentPickable;

    public void TryGrabPickable()
    {
        if (_currentPickable != null || _currentNearestPickable == null) return;

        _currentNearestPickable.Grab(_pickableHolder);
        _currentPickable = _currentNearestPickable;
    }

    public void TryDropPickable()
    {
        if (_currentPickable == null) return;

        _currentPickable.Drop();
        _currentPickable = null;
    }

    public void TryRotatePickable(Vector2 mouseDir, Transform playerCamera)
    {
        if (_currentPickable == null) return;

        _currentPickable.Rotate(mouseDir, playerCamera, _rotationSensitivity);

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<Pickable>(out Pickable pickable))
        {
            _currentNearestPickable = pickable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _currentNearestPickable = null;
    }
}
