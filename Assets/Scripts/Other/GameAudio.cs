using UnityEngine;

/// <summary>
/// Generates lightweight original game sounds at runtime: weapon, material impacts,
/// pickups, explosions and a looping ambient melody. No external audio files required.
/// </summary>
[DisallowMultipleComponent]
public class GameAudio : MonoBehaviour
{
    public enum ImpactKind { Generic, Metal, Wood, Glass, Enemy, Medkit }

    public static GameAudio Instance { get; private set; }

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float _musicVolume = 0.18f;
    [Range(0f, 1f)] [SerializeField] private float _effectsVolume = 0.65f;
    [SerializeField] private bool _playMusic = true;

    private AudioSource _musicSource;
    private static AudioClip _shotClip;
    private static AudioClip[] _metalClips;
    private static AudioClip[] _woodClips;
    private static AudioClip _woodClip;
    private static AudioClip _glassClip;
    private static AudioClip _enemyClip;
    private static AudioClip _medkitClip;
    private static AudioClip _explosionClip;
    private static AudioClip _pickupClip;
    private static AudioClip _musicClip;

    public static GameAudio EnsureInstance()
    {
        if (Instance != null) return Instance;
        GameAudio found = FindObjectOfType<GameAudio>();
        if (found != null) return found;
        return new GameObject("Game Audio").AddComponent<GameAudio>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureAudioListener();
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.spatialBlend = 0f;
        _musicSource.mute = false;
        _musicSource.ignoreListenerPause = true;
        _musicSource.volume = _musicVolume;
        if (_playMusic)
        {
            _musicSource.clip = GetMusic();
            _musicSource.Play();
        }
    }

    private void Update()
    {
        // The player can initialize this system before the camera exists.
        // Keep checking until an enabled listener is present.
        EnsureAudioListener();

        if (_musicSource != null)
        {
            _musicSource.volume = _musicVolume;
            if (_playMusic && !_musicSource.isPlaying && _musicSource.clip != null)
                _musicSource.Play();
        }
    }

    private static void EnsureAudioListener()
    {
        AudioListener listener = FindObjectOfType<AudioListener>();
        if (listener != null)
        {
            listener.enabled = true;
            AudioListener.pause = false;
            AudioListener.volume = 1f;
            return;
        }

        Camera targetCamera = Camera.main;
        if (targetCamera == null)
            targetCamera = FindObjectOfType<Camera>();

        if (targetCamera != null)
        {
            targetCamera.gameObject.AddComponent<AudioListener>();
            AudioListener.pause = false;
            AudioListener.volume = 1f;
            Debug.Log("GameAudio: AudioListener added to " + targetCamera.name);
        }
        else
            Debug.LogWarning("GameAudio: no Camera found; audio will remain silent until a camera with an AudioListener exists.");
    }

    public static void PlayShot(Vector3 position, float charge = 0f)
    {
        PlayAt(GetShot(), position, Mathf.Lerp(0.9f, 0.68f, Mathf.Clamp01(charge)), 0.95f);
    }

    public static void PlayImpact(ImpactKind kind, Vector3 position)
    {
        AudioClip clip;
        float pitch = Random.Range(0.92f, 1.08f);
        switch (kind)
        {
            case ImpactKind.Metal: clip = GetMetal(); pitch *= Random.Range(0.82f, 1.18f); break;
            case ImpactKind.Wood: clip = GetWood(); pitch *= Random.Range(0.88f, 1.12f); break;
            case ImpactKind.Glass: clip = GetGlass(); pitch *= 1.12f; break;
            case ImpactKind.Enemy: clip = GetEnemy(); break;
            case ImpactKind.Medkit: clip = GetMedkit(); break;
            default: clip = GetWood(); break;
        }
        PlayAt(clip, position, pitch, 0.75f);
    }

    public static void PlayExplosion(Vector3 position) => PlayAt(GetExplosion(), position, 1f, 1f);
    public static void PlayPickup(Vector3 position) => PlayAt(GetPickup(), position, 1f, 0.8f);

    private static void PlayAt(AudioClip clip, Vector3 position, float pitch, float volume)
    {
        if (clip == null) return;
        GameAudio audio = EnsureInstance();
        if (audio == null) return;
        AudioSource source = audio.gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.pitch = pitch;
        source.volume = audio._effectsVolume * volume;
        source.spatialBlend = 0f;
        source.mute = false;
        source.ignoreListenerPause = true;
        source.PlayOneShot(clip);
        Debug.Log("GameAudio: playing " + clip.name + " at volume " + source.volume.ToString("0.00"));
        Destroy(source, clip.length / Mathf.Max(0.1f, Mathf.Abs(pitch)) + 0.1f);
    }

    private static AudioClip GetShot() => _shotClip ?? (_shotClip = ToneClip("Shot", 0.19f, 180f, 55f, 0.22f, 0.9f));
    private static AudioClip GetMetal()
    {
        if (_metalClips == null)
        {
            _metalClips = new AudioClip[4];
            _metalClips[0] = MetalImpactClip("Metal Barrel Ring", 1180f, 0.34f, 0.56f);
            _metalClips[1] = MetalImpactClip("Metal Barrel Clang", 760f, 0.27f, 0.62f);
            _metalClips[2] = MetalImpactClip("Metal Barrel Thud", 430f, 0.21f, 0.72f);
            _metalClips[3] = MetalImpactClip("Metal Barrel Rattle", 1480f, 0.38f, 0.48f);
        }
        return _metalClips[Random.Range(0, _metalClips.Length)];
    }

    private static AudioClip GetWood()
    {
        if (_woodClips == null)
        {
            _woodClips = new AudioClip[3];
            _woodClips[0] = NoiseToneClip("Wood Impact A", 0.15f, 165f, 0.34f);
            _woodClips[1] = NoiseToneClip("Wood Impact B", 0.19f, 125f, 0.42f);
            _woodClips[2] = NoiseToneClip("Wood Impact C", 0.13f, 220f, 0.28f);
        }
        return _woodClips[Random.Range(0, _woodClips.Length)];
    }
    private static AudioClip GetGlass() => _glassClip ?? (_glassClip = ToneClip("Glass Impact", 0.28f, 1450f, 650f, 0.25f, 0.45f));
    private static AudioClip GetEnemy() => _enemyClip ?? (_enemyClip = NoiseToneClip("Enemy Hit", 0.18f, 95f, 0.5f));
    private static AudioClip GetMedkit() => _medkitClip ?? (_medkitClip = ToneClip("Medkit Break", 0.2f, 520f, 220f, 0.18f, 0.45f));
    private static AudioClip GetExplosion() => _explosionClip ?? (_explosionClip = NoiseToneClip("Explosion", 0.65f, 75f, 0.95f));
    private static AudioClip GetPickup() => _pickupClip ?? (_pickupClip = PickupChime());

    private static AudioClip MetalImpactClip(string name, float frequency, float duration, float gain)
    {
        const int rate = 44100;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];
        float phaseJitter = Random.Range(0.97f, 1.03f);
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float envelope = Mathf.Exp(-t * 9.5f) * (1f - Mathf.Clamp01(t / duration));
            float ring = Mathf.Sin(2f * Mathf.PI * frequency * phaseJitter * t);
            float overtone = Mathf.Sin(2f * Mathf.PI * frequency * 2.73f * t) * 0.34f;
            float body = Mathf.Sin(2f * Mathf.PI * frequency * 0.48f * t) * 0.55f;
            float attackNoise = Random.Range(-1f, 1f) * Mathf.Exp(-t * 95f) * 0.12f;
            data[i] = (ring * 0.65f + overtone + body + attackNoise) * envelope * gain * 0.42f;
        }
        return CreateClip(name, data, rate);
    }

    private static AudioClip ToneClip(string name, float duration, float startFrequency, float endFrequency, float harmonic, float gain)
    {
        const int rate = 44100;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float p = t / duration;
            float envelope = Mathf.Pow(1f - p, 2.2f);
            float frequency = Mathf.Lerp(startFrequency, endFrequency, p);
            float phase = 2f * Mathf.PI * frequency * t;
            data[i] = (Mathf.Sin(phase) + harmonic * Mathf.Sin(phase * 2.03f)) * envelope * gain * 0.35f;
        }
        return CreateClip(name, data, rate);
    }

    private static AudioClip NoiseToneClip(string name, float duration, float frequency, float noiseMix)
    {
        const int rate = 44100;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];
        float previousNoise = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            float p = t / duration;
            float envelope = Mathf.Pow(1f - p, name == "Explosion" ? 1.45f : 2.8f);
            float noise = Random.Range(-1f, 1f);
            previousNoise = Mathf.Lerp(previousNoise, noise, 0.35f);
            float tone = Mathf.Sin(2f * Mathf.PI * frequency * t * (1f - 0.35f * p));
            data[i] = (tone * (1f - noiseMix) + previousNoise * noiseMix) * envelope * 0.42f;
        }
        return CreateClip(name, data, rate);
    }

    private static AudioClip PickupChime()
    {
        const int rate = 44100;
        float duration = 0.38f;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];
        float[] notes = { 880f, 1174.66f, 1567.98f };
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            int note = Mathf.Min(2, Mathf.FloorToInt(t / 0.105f));
            float local = t - note * 0.105f;
            float env = Mathf.Exp(-local * 13f) * Mathf.Clamp01((duration - t) * 18f);
            data[i] = Mathf.Sin(2f * Mathf.PI * notes[note] * t) * env * 0.22f;
        }
        return CreateClip("Pickup Chime", data, rate);
    }

    private static AudioClip GetMusic()
    {
        if (_musicClip != null) return _musicClip;
        const int rate = 44100;
        const float beat = 0.31f;
        const int steps = 64;
        float duration = beat * steps;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];

        // Four changing minor-key sections, with an evolving lead, arpeggio, bass and
        // restrained kick/snare/hat pattern. Entirely original synthesized loop.
        float[] roots = { 110f, 98f, 130.81f, 87.31f };
        float[][] chords =
        {
            new float[] { 440f, 523.25f, 659.25f, 783.99f },
            new float[] { 392f, 493.88f, 587.33f, 739.99f },
            new float[] { 523.25f, 659.25f, 783.99f, 987.77f },
            new float[] { 349.23f, 440f, 523.25f, 659.25f }
        };
        int[] melodyPatternA = { 0, 2, 1, 3, 2, 1, 0, 2, 3, 2, 1, 2, 0, 1, 3, 2 };
        int[] melodyPatternB = { 2, 3, 1, 0, 1, 3, 2, 1, 0, 2, 3, 1, 2, 0, 1, 3 };

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            int step = Mathf.FloorToInt(t / beat);
            int section = (step / 16) % 4;
            int localStep = step % 16;
            float local = t - step * beat;
            int noteIndex = (section % 2 == 0 ? melodyPatternA[localStep] : melodyPatternB[localStep]);
            float leadFrequency = chords[section][noteIndex];
            float arpFrequency = chords[section][(localStep * 3 + section) % 4] * 2f;
            float bassFrequency = roots[section];

            float leadEnvelope = Mathf.Exp(-local * 3.2f);
            float arpEnvelope = Mathf.Exp(-local * 7.5f);
            float bassEnvelope = Mathf.Exp(-local * 2.4f);
            float lead = Mathf.Sin(2f * Mathf.PI * leadFrequency * t) * leadEnvelope;
            float arp = Mathf.Sin(2f * Mathf.PI * arpFrequency * t) * arpEnvelope;
            float bass = Mathf.Sin(2f * Mathf.PI * bassFrequency * t) * bassEnvelope;

            // Soft kick on the first beat of each bar and a snare-like hit on beats 2/4.
            int beatInBar = localStep % 4;
            float kick = 0f;
            if (beatInBar == 0)
                kick = Mathf.Sin(2f * Mathf.PI * (72f - 28f * Mathf.Clamp01(local / 0.14f)) * local)
                    * Mathf.Exp(-local * 24f) * 0.45f;
            float snare = 0f;
            if (beatInBar == 2)
                snare = Mathf.Sin(2f * Mathf.PI * 185f * local) * Mathf.Exp(-local * 28f) * 0.12f;

            // A quiet offbeat pulse adds motion without overpowering combat effects.
            float pulse = (localStep % 2 == 1 ? 1f : 0.45f) * Mathf.Exp(-local * 16f);
            data[i] = lead * 0.17f + arp * 0.055f + bass * 0.2f
                + kick + snare + Mathf.Sin(2f * Mathf.PI * 3200f * t) * pulse * 0.012f;
        }

        _musicClip = CreateClip("Original Dynamic Ambient Loop", data, rate);
        _musicClip.name = "Original Dynamic Ambient Loop";
        return _musicClip;
    }

    private static AudioClip CreateClip(string name, float[] samples, int rate)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}