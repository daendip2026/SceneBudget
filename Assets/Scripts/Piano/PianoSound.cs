using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PianoSound : MonoBehaviour
{
    [Serializable]
    public struct NoteClip
    {
        [Tooltip("Note the clip was recorded at, written like the key map notes, such as C4 or C#4. Use sharps, not flats.")]
        public string Note;
        public AudioClip Clip;
    }
    [Tooltip("Recorded clips, each with the note it was recorded at. Each key plays the clip with the nearest note, pitch-shifted to the key's note when the two differ.")]
    [SerializeField] private NoteClip[] _noteClips;
    [Tooltip("Fade-out time in seconds after a key is released. A negative value leaves the note playing without a fade until its clip ends.")]
    [SerializeField] private float _releaseSeconds = 0.25f;

    private AudioSource[] _sources;

    private bool[] _releasing;
    private IReadOnlyList<InputAction> _actions;
    private Action<InputAction.CallbackContext>[] _onPerformed;
    private Action<InputAction.CallbackContext>[] _onCanceled;

    /// <summary>Creates one child GameObject with an AudioSource per entry of <paramref name="keys"/>. While this component is active and enabled, plays the source of each entry when its action is performed and fades it out when that action is canceled.
    /// Call it once. If Note Clips is empty, or a Note Clips entry has no Clip or a Note that KeyMap.NoteNameToMidi rejects, it logs an error and disables this component.</summary>
    /// <param name="actions">The action of each entry, at the same index as the entry in <paramref name="keys"/>. Must have the same count as <paramref name="keys"/>.</param>
    public void Initialize(IReadOnlyList<PianoKeyDefinition> keys, IReadOnlyList<InputAction> actions)
    {
        if (_noteClips == null || _noteClips.Length == 0)
        {
            Debug.LogError("PianoSound: add at least one note clip.", this);
            enabled = false;
            return;
        }

        var noteMidi = new int[_noteClips.Length];
        for (int s = 0; s < _noteClips.Length; s++)
        {
            if (_noteClips[s].Clip == null)
            {
                Debug.LogError($"PianoSound: noteClips[{s}] ('{_noteClips[s].Note}') has no clip.", this);
                enabled = false;
                return;
            }

            try
            {
                noteMidi[s] = KeyMap.NoteNameToMidi(_noteClips[s].Note);
            }
            catch (InvalidDataException e)
            {
                Debug.LogError($"PianoSound: noteClips[{s}] {e.Message}", this);
                enabled = false;
                return;
            }
        }

        _sources = new AudioSource[keys.Count];
        _releasing = new bool[keys.Count];
        for (int i = 0; i < keys.Count; i++)
        {
            int keyMidi = keys[i].MidiNumber;
            int nearest = NoteClipMapping.Nearest(noteMidi, keyMidi);

            // Create one source per key because pitch and volume are per-source settings and each key needs its own.
            var holder = new GameObject($"Sound {keys[i].NoteName}");
            holder.transform.SetParent(transform, false);
            AudioSource source = holder.AddComponent<AudioSource>();
            source.clip = _noteClips[nearest].Clip;
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.pitch = NoteClipMapping.FrequencyRatio(noteMidi[nearest], keyMidi);
            _sources[i] = source;
        }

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

        Debug.Log($"PianoSound: {_sources.Length} sources, {_noteClips.Length} note clips", this);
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

        _releasing[index] = false;
        var source = _sources[index];
        // Restore full volume because a release fade lowers it.
        source.volume = 1f;
        source.Play();
    }

    private void OnKeyReleased(int index)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }
        _releasing[index] = true;
    }

    private void Update()
    {
        float step = Time.deltaTime / _releaseSeconds;
        for (int i = 0; i < _sources.Length; i++)
        {
            if (!_releasing[i])
            {
                continue;
            }

            var source = _sources[i];
            float volume = Mathf.MoveTowards(source.volume, 0f, step);
            source.volume = volume;
            // Compare with 0f exactly because MoveTowards returns exactly 0 once the remaining volume is at most step.
            if (volume > 0f)
            {
                continue;
            }
            source.Stop();
            _releasing[i] = false;
        }
    }
}
