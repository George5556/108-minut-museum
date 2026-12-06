using UnityEngine;

namespace Museum
{
    public class MuseumAudio : MonoBehaviour
    {
        public static MuseumAudio Instance { get; private set; }

        private AudioSource _ui;
        private AudioSource _ambient;

        private void Awake()
        {
            Instance = this;
            _ui = gameObject.AddComponent<AudioSource>();
            _ui.playOnAwake = false;
            _ui.spatialBlend = 0f;
            _ui.volume = 0.55f;

            _ambient = gameObject.AddComponent<AudioSource>();
            _ambient.playOnAwake = false;
            _ambient.loop = true;
            _ambient.spatialBlend = 0f;
            _ambient.volume = 0.10f;
            _ambient.clip = BuildAmbient();
        }

        private void Start()
        {
            if (_ambient.clip != null) _ambient.Play();
        }

        public void Beep(float frequency = 880f, float duration = 0.07f, float volume = 0.35f)
        {
            PlayTone("UI", frequency, duration, volume);
        }

        public void Success()
        {
            PlayTone("Success1", 660f, 0.09f, 0.35f);
            PlayTone("Success2", 990f, 0.16f, 0.30f);
        }

        public void Error()
        {
            PlayTone("Error", 180f, 0.22f, 0.35f);
        }

        public void Engine()
        {
            PlayTone("Engine", 70f, 1.8f, 0.45f);
        }

        private void PlayTone(string name, float frequency, float duration, float volume)
        {
            int sampleRate = 44100;
            int samples = Mathf.Max(16, Mathf.RoundToInt(sampleRate * duration));
            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(t / 0.01f) * Mathf.Clamp01((duration - t) / 0.05f);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.45f;
            }
            clip.SetData(data, 0);
            _ui.PlayOneShot(clip, volume);
        }

        private AudioClip BuildAmbient()
        {
            int sampleRate = 22050;
            int samples = sampleRate * 4;
            AudioClip clip = AudioClip.Create("MuseumAmbient", samples, 1, sampleRate, false);
            float[] data = new float[samples];
            System.Random rng = new System.Random(108);
            float noise = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sampleRate;
                noise = Mathf.Lerp(noise, (float)rng.NextDouble() * 2f - 1f, 0.008f);
                float hum = Mathf.Sin(2f * Mathf.PI * 48f * t) * 0.055f;
                float air = noise * 0.018f;
                data[i] = hum + air;
            }
            clip.SetData(data, 0);
            return clip;
        }
    }
}
