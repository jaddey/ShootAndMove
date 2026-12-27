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
    private static AudioClip _metalClip;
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
            case ImpactKind.Metal: clip = GetMetal(); break;
            case ImpactKind.Wood: clip = GetWood(); break;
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
    private static AudioClip GetMetal() => _metalClip ?? (_metalClip = ToneClip("Metal Impact", 0.22f, 920f, 280f, 0.42f, 0.55f));
    private static AudioClip GetWood() => _woodClip ?? (_woodClip = NoiseToneClip("Wood Impact", 0.16f, 180f, 0.3f));
    private static AudioClip GetGlass() => _glassClip ?? (_glassClip = ToneClip("Glass Impact", 0.28f, 1450f, 650f, 0.25f, 0.45f));
    private static AudioClip GetEnemy() => _enemyClip ?? (_enemyClip = NoiseToneClip("Enemy Hit", 0.18f, 95f, 0.5f));
    private static AudioClip GetMedkit() => _medkitClip ?? (_medkitClip = ToneClip("Medkit Break", 0.2f, 520f, 220f, 0.18f, 0.45f));
    private static AudioClip GetExplosion() => _explosionClip ?? (_explosionClip = NoiseToneClip("Explosion", 0.65f, 75f, 0.95f));
    private static AudioClip GetPickup() => _pickupClip ?? (_pickupClip = PickupChime());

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
        const float beat = 0.36f;
        const int steps = 32;
        float duration = beat * steps;
        int count = Mathf.CeilToInt(duration * rate);
        float[] data = new float[count];
        // Original minor-key synth motif; bass pulse plus a simple repeating lead.
        float[] melody = { 440f, 523.25f, 587.33f, 659.25f, 587.33f, 523.25f, 392f, 440f,
                           440f, 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 523.25f, 392f };
        float[] bass = { 110f, 110f, 130.81f, 130.81f, 146.83f, 146.83f, 98f, 98f };
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)rate;
            int step = Mathf.FloorToInt(t / beat);
            float local = t - step * beat;
            float leadFrequency = melody[step % melody.Length];
            float bassFrequency = bass[(step / 4) % bass.Length];
            float leadEnvelope = Mathf.Exp(-local * 3.8f);
            float bassEnvelope = Mathf.Exp(-local * 2.0f);
            float lead = Mathf.Sin(2f * Mathf.PI * leadFrequency * t) * leadEnvelope;
            float softHarmonic = Mathf.Sin(2f * Mathf.PI * leadFrequency * 2f * t) * leadEnvelope * 0.18f;
            float low = Mathf.Sin(2f * Mathf.PI * bassFrequency * t) * bassEnvelope * 0.38f;
            data[i] = (lead * 0.19f + softHarmonic * 0.19f + low * 0.14f);
        }
        _musicClip = CreateClip("Original Ambient Game Loop", data, rate);
        _musicClip.name = "Original Ambient Game Loop";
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