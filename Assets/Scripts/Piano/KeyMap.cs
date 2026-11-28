using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// Do not rename fields of these two classes: JsonUtility matches them to JSON property names.
[Serializable]
public class KeyMapEntryData
{
    public string key;
    public string note;
}

[Serializable]
public class KeyMapData
{
    public string version;
    public string controlKey;
    public KeyMapEntryData[] keys;
}

public sealed class PianoKeyDefinition
{
    public Key Key { get; }
    public string NoteName { get; }
    public int MidiNumber { get; }

    public PianoKeyDefinition(Key key, string noteName, int midiNumber)
    {
        Key = key;
        NoteName = noteName;
        MidiNumber = midiNumber;
    }
}

/// <summary>A key map whose Version is not empty or white space, whose Keys is non-empty, uses each keyboard key at most once and never ControlKey, and lists notes in strictly rising pitch.</summary>
public sealed class KeyMap
{
    public string Version { get; }
    public Key ControlKey { get; }
    public IReadOnlyList<PianoKeyDefinition> Keys { get; }

    private KeyMap(string version, Key controlKey, List<PianoKeyDefinition> keys)
    {
        Version = version;
        ControlKey = controlKey;
        Keys = keys;
    }

    /// <summary>Throws if the file does not exist or Parse rejects its contents.</summary>
    public static KeyMap LoadFromStreamingAssets(string relativePath)
    {
        string path = Path.Combine(Application.streamingAssetsPath, relativePath);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"KeyMap: file not found: {path}");
        }
        return Parse(File.ReadAllText(path));
    }

    /// <summary>Throws InvalidDataException, whose message names the failing field or entry, when a field is missing or invalid or the keys break a rule in the KeyMap summary.
    /// For malformed JSON, it can also throw exceptions of other types.</summary>
    public static KeyMap Parse(string json)
    {
        KeyMapData data = JsonUtility.FromJson<KeyMapData>(json);
        if (data == null || data.keys == null || data.keys.Length == 0)
        {
            throw new InvalidDataException("KeyMap: 'keys' is missing or empty.");
        }
        if (string.IsNullOrWhiteSpace(data.version))
        {
            throw new InvalidDataException("KeyMap: 'version' is missing.");
        }
        if (!TryParseKey(data.controlKey, out Key controlKey))
        {
            throw new InvalidDataException($"KeyMap: unknown controlKey '{data.controlKey}'.");
        }

        var keys = new List<PianoKeyDefinition>(data.keys.Length);
        var usedKeys = new HashSet<Key>();
        int previousMidi = int.MinValue;

        for (int i = 0; i < data.keys.Length; i++)
        {
            KeyMapEntryData entry = data.keys[i];
            if (entry == null || string.IsNullOrEmpty(entry.key) || string.IsNullOrEmpty(entry.note))
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] needs both 'key' and 'note'.");
            }
            if (!TryParseKey(entry.key, out Key key))
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] unknown key '{entry.key}'.");
            }
            if (key == controlKey)
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] uses the control key '{entry.key}'.");
            }
            if (!usedKeys.Add(key))
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] duplicate key '{entry.key}'.");
            }

            int midi;
            try
            {
                midi = NoteNameToMidi(entry.note);
            }
            catch (InvalidDataException e)
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] {e.Message}", e);
            }
            // Rising pitch also rejects a repeated note, which would attach two PianoKeys to one model key.
            if (midi <= previousMidi)
            {
                throw new InvalidDataException($"KeyMap: keys[{i}] note '{entry.note}' is not above the previous note.");
            }
            previousMidi = midi;

            keys.Add(new PianoKeyDefinition(key, entry.note, midi));
        }

        return new KeyMap(data.version, controlKey, keys);
    }

    /// <summary>Converts a key name to a Key that Keyboard's indexer accepts.</summary>
    private static bool TryParseKey(string text, out Key key)
    {
        return Enum.TryParse(text, out key)
            && Enum.IsDefined(typeof(Key), key)
            && key != Key.None;
    }

    /// <summary>Converts a note name such as "C#4" to a MIDI number, with C4 = 60.</summary>
    /// <exception cref="InvalidDataException">The note is not a letter from A to G in either case, followed by an optional "#" and a non-negative octave number.</exception>
    public static int NoteNameToMidi(string note)
    {
        if (string.IsNullOrEmpty(note) || note.Length < 2)
        {
            throw new InvalidDataException($"note '{note}' is malformed.");
        }

        int semitone = char.ToUpperInvariant(note[0]) switch
        {
            'C' => 0,
            'D' => 2,
            'E' => 4,
            'F' => 5,
            'G' => 7,
            'A' => 9,
            'B' => 11,
            _ => throw new InvalidDataException($"note '{note}' has an unknown letter."),
        };

        int cursor = 1;
        if (note[cursor] == '#')
        {
            semitone += 1;
            cursor++;
        }

        if (!int.TryParse(note.Substring(cursor), NumberStyles.None, CultureInfo.InvariantCulture, out int octave))
        {
            throw new InvalidDataException($"note '{note}' has no octave number.");
        }

        return (octave + 1) * 12 + semitone;
    }
}
