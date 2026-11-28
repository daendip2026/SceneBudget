using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>While this component is active and enabled, keeps the actions returned by Initialize enabled.
/// Disabling this component or its GameObject raises the canceled event of every action whose key is held.</summary>
public sealed class PianoKeyInput : MonoBehaviour
{
    private InputActionMap _map;

    private void OnEnable()
    {
        _map?.Enable();
    }

    private void OnDisable()
    {
        _map?.Disable();
    }

    private void OnDestroy()
    {
        _map?.Dispose();
    }

    /// <summary>Creates one Button action per entry of <paramref name="keys"/>, bound to that entry's Key on any keyboard, in the same order. Call it once.
    /// If no keyboard is connected, it logs an error and disables this component.</summary>
    /// <returns>The actions, or null if no keyboard is connected.</returns>
    public IReadOnlyList<InputAction> Initialize(IReadOnlyList<PianoKeyDefinition> keys)
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            Debug.LogError("PianoKeyInput: connect a keyboard.", this);
            enabled = false;
            return null;
        }

        _map = new InputActionMap("Piano");
        foreach (var definition in keys)
        {
            // Binding paths use control names such as "2", not Key enum names such as "Digit2".
            string controlName = keyboard[definition.Key].name;
            _map.AddAction(definition.NoteName, InputActionType.Button, $"<Keyboard>/{controlName}");
        }

        // Enable here because OnEnable ran before the map existed.
        if (isActiveAndEnabled)
        {
            _map.Enable();
        }
        return _map.actions;
    }
}
