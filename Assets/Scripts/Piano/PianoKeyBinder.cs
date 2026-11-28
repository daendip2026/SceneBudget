using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>In Awake, attaches a PianoKey to the key under Keys Root for each key map note.
/// Keys follows Map.Keys order. On failure, logs an error, disables this component, and leaves Map null and Keys empty.</summary>
public sealed class PianoKeyBinder : MonoBehaviour
{
    [Tooltip("Path of the key map file under the StreamingAssets folder, such as piano/keymap.json.")]
    [SerializeField] private string _keyMapPath = "piano/keymap.json";
    [Tooltip("Model node whose direct children are the keys, named after key map notes such as C4 or C#4.")]
    [SerializeField] private Transform _keysRoot;

    private const float PressedAngleDegrees = 4f;

    private readonly List<PianoKey> _keys = new List<PianoKey>();

    public KeyMap Map { get; private set; }
    public IReadOnlyList<PianoKey> Keys => _keys;

    private void Awake()
    {
        if (_keysRoot == null)
        {
            Debug.LogError("PianoKeyBinder: assign Keys Root.", this);
            enabled = false;
            return;
        }

        KeyMap map;
        // Catch all exceptions because KeyMap.Parse can throw types other than InvalidDataException for malformed JSON.
        try
        {
            map = KeyMap.LoadFromStreamingAssets(_keyMapPath);
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message, this);
            enabled = false;
            return;
        }

        // Find every key node before attaching any,
        // so Awake returns before adding a PianoKey when a note is missing from the model.
        var nodes = new List<Transform>(map.Keys.Count);
        foreach (PianoKeyDefinition definition in map.Keys)
        {
            Transform node = _keysRoot.Find(definition.NoteName);
            if (node == null)
            {
                Debug.LogError($"PianoKeyBinder: '{_keysRoot.name}' has no child named '{definition.NoteName}'.", this);
                enabled = false;
                return;
            }
            nodes.Add(node);
        }

        foreach (Transform node in nodes)
        {
            var key = node.gameObject.AddComponent<PianoKey>();
            key.Initialize(PressedAngleDegrees);
            _keys.Add(key);
        }

        // Set Map last so that every return above leaves it null, as the summary promises.
        Map = map;
        Debug.Log($"KeyMap v{Map.Version}: {_keys.Count} keys bound", this);
    }
}
