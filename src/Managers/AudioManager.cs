using Microsoft.Xna.Framework.Audio;
using System;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Generates and plays a lightweight procedural background music loop.
    /// This avoids shipping audio assets while still giving the game ambience.
    /// </summary>
    public class AudioManager : IDisposable
    {
        private const int SampleRate = 44100;
        private const int BufferSeconds = 2;
        private const int TargetQueuedBuffers = 3;
        private const float TwoPi = MathF.PI * 2f;

        private DynamicSoundEffectInstance? music;
        private double sampleClock;
        private float volume = 0.28f;
        private bool isReady;
        private bool disposed;

        private readonly int[] melody = { 0, 3, 5, 7, 10, 7, 5, 3, 0, 3, 5, 12, 10, 7, 5, 3 };
        private readonly int[] bass = { -12, -12, -5, -5, -8, -8, -3, -3 };

        public void Initialize()
        {
            try
            {
                music = new DynamicSoundEffectInstance(SampleRate, AudioChannels.Mono);
                music.BufferNeeded += (_, _) => QueueMusicBuffers();
                isReady = true;
                QueueMusicBuffers();
            }
            catch
            {
                isReady = false;
                music = null;
            }
        }

        public void PlayMusic()
        {
            if (!isReady || music == null) return;

            QueueMusicBuffers();
            if (music.State != SoundState.Playing)
            {
                music.Play();
            }
        }

        public void StopMusic()
        {
            music?.Stop();
        }

        public void SetVolume(float value)
        {
            volume = Math.Clamp(value, 0f, 1f);
        }

        public void Update()
        {
            if (!isReady || music == null) return;
            QueueMusicBuffers();
        }

        private void QueueMusicBuffers()
        {
            if (music == null) return;

            while (music.PendingBufferCount < TargetQueuedBuffers)
            {
                music.SubmitBuffer(CreateMusicBuffer(BufferSeconds));
            }
        }

        private byte[] CreateMusicBuffer(int seconds)
        {
            int sampleCount = SampleRate * seconds;
            byte[] buffer = new byte[sampleCount * sizeof(short)];

            for (int i = 0; i < sampleCount; i++)
            {
                double time = sampleClock / SampleRate;
                float sample = ComposeSample((float)time);
                short pcm = (short)Math.Clamp(sample * short.MaxValue * volume, short.MinValue, short.MaxValue);

                int byteIndex = i * 2;
                buffer[byteIndex] = (byte)(pcm & 0xff);
                buffer[byteIndex + 1] = (byte)((pcm >> 8) & 0xff);
                sampleClock++;
            }

            return buffer;
        }

        private float ComposeSample(float time)
        {
            float beat = time * 1.25f;
            int melodyIndex = ((int)(beat * 2f)) % melody.Length;
            int bassIndex = ((int)(beat * 0.5f)) % bass.Length;

            float root = 220f;
            float melodyFreq = NoteToFrequency(root, melody[melodyIndex]);
            float bassFreq = NoteToFrequency(root, bass[bassIndex]);

            float slowPulse = 0.68f + 0.32f * MathF.Sin(TwoPi * beat * 0.25f);
            float noteGate = SmoothGate((beat * 2f) % 1f);

            float pad = SoftSine(time, root * 0.5f) * 0.28f;
            pad += SoftSine(time, NoteToFrequency(root, 7) * 0.5f) * 0.18f;

            float lead = Triangle(time, melodyFreq) * 0.18f * noteGate;
            float shimmer = SoftSine(time, melodyFreq * 2f) * 0.06f * noteGate;
            float low = SoftSine(time, bassFreq) * 0.24f;

            return (pad * slowPulse) + lead + shimmer + low;
        }

        private static float NoteToFrequency(float root, int semitoneOffset)
        {
            return root * MathF.Pow(2f, semitoneOffset / 12f);
        }

        private static float SoftSine(float time, float frequency)
        {
            return MathF.Sin(TwoPi * frequency * time);
        }

        private static float Triangle(float time, float frequency)
        {
            float phase = (time * frequency) % 1f;
            return 4f * MathF.Abs(phase - 0.5f) - 1f;
        }

        private static float SmoothGate(float phase)
        {
            float attack = Math.Clamp(phase / 0.12f, 0f, 1f);
            float release = Math.Clamp((1f - phase) / 0.38f, 0f, 1f);
            return attack * release;
        }

        public void Dispose()
        {
            if (disposed) return;

            disposed = true;
            if (music != null)
            {
                music.Stop();
                music.Dispose();
                music = null;
            }
        }
    }
}
