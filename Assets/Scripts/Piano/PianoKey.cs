using UnityEngine;

/// <summary>Press lowers the front edge of this key by the angle given to Initialize, and Release restores zero local rotation.
/// Call Initialize before Press. The key must rest at zero local rotation, with its pivot on its rear bottom edge, the line the key tilts around, and its front toward local -Z.</summary>
public sealed class PianoKey : MonoBehaviour
{
    private float _pressedAngleDegrees;

    public bool IsPressed { get; private set; }

    public void Initialize(float pressedAngleDegrees)
    {
        _pressedAngleDegrees = pressedAngleDegrees;
    }

    public void Press()
    {
        if (IsPressed)
        {
            return;
        }
        IsPressed = true;
        // A negative angle about X lowers the front edge
        // because the key extends toward -Z from its origin.
        transform.localRotation = Quaternion.Euler(-_pressedAngleDegrees, 0f, 0f);
    }

    public void Release()
    {
        if (!IsPressed)
        {
            return;
        }
        IsPressed = false;
        transform.localRotation = Quaternion.identity;
    }
}
