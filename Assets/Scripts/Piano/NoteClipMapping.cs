using System;
using UnityEngine;

public static class NoteClipMapping
{
    /// <summary>Returns the index of the note in <paramref name="noteMidi"/> closest to <paramref name="keyMidi"/>. On a tie, returns the earlier index.</summary>
    /// <param name="noteMidi">Must not be null or empty.</param>
    public static int Nearest(int[] noteMidi, int keyMidi)
    {
        if (noteMidi == null || noteMidi.Length == 0)
        {
            throw new ArgumentException("Needs at least one note.", nameof(noteMidi));
        }

        int best = 0;
        for (int s = 1; s < noteMidi.Length; s++)
        {
            if (Mathf.Abs(noteMidi[s] - keyMidi) < Mathf.Abs(noteMidi[best] - keyMidi))
            {
                best = s;
            }
        }
        return best;
    }

    /// <summary>Returns the frequency of <paramref name="keyMidi"/> divided by the frequency of <paramref name="noteMidi"/>, such as 2 for one octave up.</summary>
    public static float FrequencyRatio(int noteMidi, int keyMidi)
    {
        // In equal temperament one semitone is a frequency ratio of 2^(1/12).
        return Mathf.Pow(2f, (keyMidi - noteMidi) / 12f);
    }
}
