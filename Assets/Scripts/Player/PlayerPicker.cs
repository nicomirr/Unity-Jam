using Game.Objects;
using UnityEngine;
using System.Collections.Generic;

public class PlayerPicker : MonoBehaviour
{
    [Range(0, 0.65f)] [SerializeField] private float _rotationSensitivity = 0.2f;

    [SerializeField] private Transform _pickableHolder;

    private List<Pickable> _pickablesInRange = new();

    private Pickable _currentPickable;

    private void FixedUpdate()
    {
        if (_currentPickable == null) return;

        _currentPickable.UpdateHeldPhysics(_pickableHolder.position);
    }

    public void TryGrabPickable()
    {
        if (_currentPickable != null) return;

        Pickable nearestPickable = GetNearestPickable();

        if (nearestPickable == null) return;

        nearestPickable.Grab();
        _currentPickable = nearestPickable;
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

    private Pickable GetNearestPickable()
    {
        Pickable nearestPickable = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Pickable pickable in _pickablesInRange)
        {
            if (pickable == null) continue;

            float distance = Vector3.SqrMagnitude(
                pickable.transform.position - this.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPickable = pickable;
            }
        }

        return nearestPickable;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Pickable pickable))
            return;

        if (!_pickablesInRange.Contains(pickable))
        {
            _pickablesInRange.Add(pickable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out Pickable pickable))
            return;

        _pickablesInRange.Remove(pickable);
    }
}
