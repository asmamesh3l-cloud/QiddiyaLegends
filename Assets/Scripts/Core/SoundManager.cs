using UnityEngine;

/// <summary>
/// Generates cheerful musical melodies procedurally (no audio files needed).
/// Each zone has a unique ascending arpeggio that plays on stamp collection.
/// Mirrors the web game's Web Audio API sound synthesis.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────
    public static SoundManager Instance { get; private set; }

    private AudioSource audioSource;

    // ─── Zone melodies (frequencies in Hz) ───────────────────────────
    // Each melody is an ascending arpeggio that feels rewarding and joyful.
    private readonly float[][] zoneMelodies = new float[][]
    {
        // Speed: C5 E5 G5 C6 — majestic fanfare
        new float[] { 523.25f, 659.25f, 783.99f, 1046.50f },
        // Adventure: D5 F#5 A5 D6 — triumphant
        new float[] { 587.33f, 739.99f, 880.00f, 1174.66f },
        // Entertainment: E5 A5 B5 E6 C6 — magical sparkle
        new float[] { 659.25f, 880.00f, 987.77f, 1046.50f, 1318.51f },
        // Exploration: G5 B5 D6 G6 — serene uplifting
        new float[] { 783.99f, 987.77f, 1174.66f, 1567.98f },
    };

    // Note durations (seconds) per melody
    private readonly float[][] zoneDurations = new float[][]
    {
        new float[] { 0.15f, 0.15f, 0.15f, 0.30f },
        new float[] { 0.15f, 0.15f, 0.15f, 0.30f },
        new float[] { 0.12f, 0.12f, 0.12f, 0.12f, 0.30f },
        new float[] { 0.15f, 0.15f, 0.15f, 0.35f },
    };

    // ─── Victory fanfare notes ────────────────────────────────────────
    private readonly float[] victoryMelody = new float[]
    {
        523.25f, 659.25f, 783.99f, 1046.50f,
        1046.50f, 1318.51f, 1567.98f, 2093.00f
    };
    private readonly float[] victoryDurations = new float[]
    {
        0.12f, 0.12f, 0.12f, 0.25f,
        0.12f, 0.12f, 0.12f, 0.50f
    };

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Plays a cheerful melody for the given zone index (0=speed, 1=adventure, etc.).
    /// Uses coroutine to play notes in sequence.
    /// </summary>
    public void PlayStampSound(int zoneIndex)
    {
        if (zoneIndex < 0 || zoneIndex >= zoneMelodies.Length) return;
        StartCoroutine(PlayMelodyCoroutine(zoneMelodies[zoneIndex], zoneDurations[zoneIndex]));
    }

    /// <summary>
    /// Plays a short UI click sound.
    /// </summary>
    public void PlayClickSound()
    {
        PlayTone(880f, 0.08f, 0.15f);
        StartCoroutine(PlayDelayedTone(1320f, 0.04f, 0.06f, 0.08f));
    }

    /// <summary>
    /// Plays a correct quiz answer sound (ascending triad).
    /// </summary>
    public void PlayCorrectSound()
    {
        float[] notes = { 659.25f, 783.99f, 987.77f, 1318.51f };
        float[] durations = { 0.15f, 0.15f, 0.15f, 0.15f };
        StartCoroutine(PlayMelodyCoroutine(notes, durations));
    }

    /// <summary>
    /// Plays a wrong quiz answer sound (descending buzz).
    /// </summary>
    public void PlayWrongSound()
    {
        PlayTone(311.13f, 0.2f, 0.15f, true);
        StartCoroutine(PlayDelayedTone(233.08f, 0.1f, 0.3f, 0.15f, true));
    }

    /// <summary>
    /// Plays a triumphant victory fanfare (for ceremony / all complete).
    /// </summary>
    public void PlayVictorySound()
    {
        StartCoroutine(PlayMelodyCoroutine(victoryMelody, victoryDurations));
    }

    /// <summary>
    /// Coroutine that plays a sequence of notes with their durations.
    /// Each note gets a main tone (triangle-like) + a softer harmony.
    /// </summary>
    private System.Collections.IEnumerator PlayMelodyCoroutine(float[] freqs, float[] durations)
    {
        for (int i = 0; i < freqs.Length; i++)
        {
            float freq = freqs[i];
            float dur = durations[i];

            // Main melody note — bright
            PlayTone(freq, dur, 0.25f);
            // Harmony layer — softer, one octave down
            PlayTone(freq / 2f, dur, 0.08f);

            yield return new WaitForSeconds(dur);
        }

        // Sparkle shimmer at the end
        float[] sparkle = { 1567.98f, 2093.00f, 2637.02f };
        for (int i = 0; i < sparkle.Length; i++)
        {
            PlayTone(sparkle[i], 0.3f, 0.06f);
            yield return new WaitForSeconds(0.04f);
        }
    }

    /// <summary>
    /// Plays a single tone with a quick attack and smooth decay envelope.
    /// </summary>
    private void PlayTone(float frequency, float duration, float volume, bool useSawtooth = false)
    {
        int sampleRate = AudioSettings.outputSampleRate;
        int samples = Mathf.CeilToInt(sampleRate * duration);
        AudioClip clip = AudioClip.Create("tone", samples, 1, sampleRate, false);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            // Envelope: quick attack, exponential decay
            float envelope = Mathf.Exp(-t * 5f / duration) * (1f - Mathf.Exp(-t * sampleRate * 0.001f));
            // Waveform
            float wave;
            if (useSawtooth)
            {
                wave = 2f * (frequency * t - Mathf.Floor(frequency * t + 0.5f));
            }
            else
            {
                // Triangle wave (bright and cheerful)
                float phase = frequency * t;
                wave = 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f;
            }
            data[i] = wave * envelope * volume;
        }

        clip.SetData(data, 0);
        audioSource.PlayOneShot(clip, 1f);
    }

    /// <summary>
    /// Plays a delayed tone (for sequencing harmony notes).
    /// </summary>
    private System.Collections.IEnumerator PlayDelayedTone(float freq, float delay, float duration, float volume, bool useSawtooth = false)
    {
        yield return new WaitForSeconds(delay);
        PlayTone(freq, duration, volume, useSawtooth);
    }
}