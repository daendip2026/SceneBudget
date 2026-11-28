using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Initializes PianoKeyInput, PianoKeyMotion, and PianoSound on this GameObject in Start, with the key map that PianoKeyBinder loaded.
/// If the key map did not load or no keyboard is connected, logs an error and disables itself and every component it could not initialize.</summary>
[RequireComponent(typeof(PianoKeyBinder), typeof(PianoKeyInput))]
[RequireComponent(typeof(PianoKeyMotion), typeof(PianoSound))]
public sealed class PianoSetup : MonoBehaviour
{
    private void Start()
    {
        var binder = GetComponent<PianoKeyBinder>();
        var input = GetComponent<PianoKeyInput>();
        var motion = GetComponent<PianoKeyMotion>();
        var sound = GetComponent<PianoSound>();

        if (binder.Map == null)
        {
            Debug.LogError("PianoSetup: the key map did not load. See the PianoKeyBinder error.", this);
            input.enabled = false;
            motion.enabled = false;
            sound.enabled = false;
            enabled = false;
            return;
        }

        IReadOnlyList<InputAction> actions = input.Initialize(binder.Map.Keys);

        if (actions == null)
        {
            Debug.LogError("PianoSetup: no input actions. See the PianoKeyInput error.", this);
            motion.enabled = false;
            sound.enabled = false;
            enabled = false;
            return;
        }

        motion.Initialize(binder.Keys, actions);
        sound.Initialize(binder.Map.Keys, actions);
    }
}
