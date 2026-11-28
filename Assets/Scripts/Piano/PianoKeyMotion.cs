using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PianoKeyMotion : MonoBehaviour
{
    private IReadOnlyList<PianoKey> _keys;
    private IReadOnlyList<InputAction> _actions;
    private Action<InputAction.CallbackContext>[] _onPerformed;
    private Action<InputAction.CallbackContext>[] _onCanceled;

    /// <summary>While this component is active and enabled, presses each key in <paramref name="keys"/> when its action is performed and releases it when that action is canceled. Call it once.</summary>
    /// <param name="actions">The action of each key, at the same index as the key in <paramref name="keys"/>. Must have the same count as <paramref name="keys"/>.</param>
    public void Initialize(IReadOnlyList<PianoKey> keys, IReadOnlyList<InputAction> actions)
    {
        _keys = keys;
        _onPerformed = new Action<InputAction.CallbackContext>[actions.Count];
        _onCanceled = new Action<InputAction.CallbackContext>[actions.Count];
        for (int i = 0; i < actions.Count; i++)
        {
            // Copy i because every lambda would otherwise capture the same loop variable and read its value after the loop ends.
            int index = i;
            _onPerformed[i] = context => OnKeyPressed(index);
            _onCanceled[i] = context => OnKeyReleased(index);
            actions[i].performed += _onPerformed[i];
            actions[i].canceled += _onCanceled[i];
        }
        _actions = actions;
    }

    private void OnDestroy()
    {
        if (_actions == null)
        {
            return;
        }
        for (int i = 0; i < _actions.Count; i++)
        {
            _actions[i].performed -= _onPerformed[i];
            _actions[i].canceled -= _onCanceled[i];
        }
    }

    private void OnKeyPressed(int index)
    {
        // Return while this component is disabled or its GameObject is inactive because the callbacks stay subscribed until OnDestroy.
        if (!isActiveAndEnabled)
        {
            return;
        }
        _keys[index].Press();
    }

    private void OnKeyReleased(int index)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }
        _keys[index].Release();
    }
}
