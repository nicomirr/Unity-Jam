using UnityEngine;

[CreateAssetMenu(fileName = "PickableSettings", menuName = "Scriptable Objects/PickableSettings")]
public class PickableSettings : ScriptableObject
{
    [Header("Movement")]
    [Tooltip("Que tan rápido/fuerte se mueve el objeto")]
    [SerializeField] private float _holdStrength = 35f;
    public float HoldStrength => _holdStrength;

    [Tooltip("Disminuye/amortigua el efecto rebote causado por _holdStrength")]
    [SerializeField] private float _holdDamping = 10f;
    public float HoldDamping => _holdDamping;

    [Tooltip("Limita la aceleración causada por _holdStrength")]
    [SerializeField] private float _maxHoldAcceleration = 50f;
    public float MaxHoldAcceleration => _maxHoldAcceleration;

    [Header("Rotation")]
    [Tooltip("Que tan rápido/fuerte rota el objeto")]
    [SerializeField] private float _rotationStrength = 25f;
    public float RotationStrength => _rotationStrength;

    [Tooltip("Disminuye/amortigua el efecto rebote causado por _rotationStrength")]
    [SerializeField] private float _rotationDamping = 8f;
    public float RotationDamping => _rotationDamping;

    [Tooltip("Limita la aceleración causada por _rotationStrength")]
    [SerializeField] private float _maxAngularAcceleration = 30f;
    public float MaxAngularAcceleration => _maxAngularAcceleration;
}
