using System;
using System.IO;
using System.Text;
using Project.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Project.EditorTools
{
    public static class SupplyRunSfxGenerator
    {
        private const int SampleRate = 44100;
        private const string AssetFolder = "Assets/_Project/Audio";

        [MenuItem("Tools/Project/Generate Supply Run SFX")]
        public static void GenerateAll()
        {
            string diskFolder = Path.Combine(Application.dataPath, "_Project", "Audio");
            Directory.CreateDirectory(diskFolder);

            WriteWav(Path.Combine(diskFolder, "sfx_pickup.wav"), GeneratePickup(0.17f), 0.65f);
            WriteWav(Path.Combine(diskFolder, "sfx_hit.wav"), GenerateHit(0.22f), 0.85f);
            WriteWav(Path.Combine(diskFolder, "sfx_die.wav"), GenerateDie(0.60f), 0.85f);
            WriteWav(Path.Combine(diskFolder, "sfx_leave.wav"), GenerateLeave(0.26f), 0.72f);
            WriteWav(Path.Combine(diskFolder, "sfx_extract_success.wav"), GenerateExtractSuccess(0.62f), 0.80f);
            WriteWav(Path.Combine(diskFolder, "sfx_button_click.wav"), GenerateButtonClick(0.065f), 0.55f);

            AssetDatabase.Refresh();

            bool wired = TryAutoWireSfxPlayer();
            if (wired)
            {
                Debug.Log($"Generated 6 SFX files in {AssetFolder} and assigned them to SfxPlayer. Press Ctrl+S to save the scene.");
            }
            else
            {
                Debug.Log($"Generated 6 SFX files in {AssetFolder}. No SfxPlayer found in the open scene—drag them in manually.");
            }
        }

        private static bool TryAutoWireSfxPlayer()
        {
            SfxPlayer sfxPlayer = UnityEngine.Object.FindFirstObjectByType<SfxPlayer>(FindObjectsInactive.Include);
            if (sfxPlayer == null) return false;

            var so = new SerializedObject(sfxPlayer);
            AssignClip(so, "pickupClip", $"{AssetFolder}/sfx_pickup.wav");
            AssignClip(so, "hitClip", $"{AssetFolder}/sfx_hit.wav");
            AssignClip(so, "deathClip", $"{AssetFolder}/sfx_die.wav");
            AssignClip(so, "leaveClip", $"{AssetFolder}/sfx_leave.wav");
            AssignClip(so, "extractSuccessClip", $"{AssetFolder}/sfx_extract_success.wav");
            AssignClip(so, "buttonClickClip", $"{AssetFolder}/sfx_button_click.wav");
            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(sfxPlayer);
            if (!Application.isPlaying)
            {
                EditorSceneManager.MarkSceneDirty(sfxPlayer.gameObject.scene);
            }

            return true;
        }

        private static void AssignClip(SerializedObject so, string fieldName, string assetPath)
        {
            SerializedProperty prop = so.FindProperty(fieldName);
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (prop != null && clip != null)
            {
                prop.objectReferenceValue = clip;
            }
        }

        // Cozy two-note upward chime (G5 -> C6), soft enough for frequent pickups.
        private static float[] GeneratePickup(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float freq = t < 0.055f ? 783.99f : 1046.50f;
                phase = AdvancePhase(phase, freq);

                float env = t < 0.055f
                    ? Mathf.Exp(-t * 14f)
                    : Mathf.Exp(-(t - 0.055f) * 20f);

                samples[i] = env * (0.65f * Sine(phase) + 0.35f * Triangle(phase));
            }

            return samples;
        }

        // Punchy low impact thud + short filtered crunch noise.
        private static float[] GenerateHit(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];
            var rng = new System.Random(42);
            float phase = 0f;
            float lpNoise = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float norm = (float)i / count;

                float freq = Mathf.Lerp(190f, 48f, Mathf.Pow(norm, 0.45f));
                phase = AdvancePhase(phase, freq);

                float rawNoise = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpNoise += 0.22f * (rawNoise - lpNoise);

                float bodyEnv = Mathf.Exp(-t * 16f);
                float noiseEnv = Mathf.Exp(-t * 28f);

                samples[i] = bodyEnv * (0.75f * Sine(phase) + 0.25f * Triangle(phase))
                           + noiseEnv * 0.55f * lpNoise;
            }

            return samples;
        }

        // Descending 3-step defeat cue dropping into a low rumble.
        private static float[] GenerateDie(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];
            var rng = new System.Random(101);
            float phase = 0f;
            float lpNoise = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float freq;
                if (t < 0.15f)
                {
                    freq = Mathf.Lerp(329.63f, 293.66f, t / 0.15f);
                }
                else if (t < 0.30f)
                {
                    freq = Mathf.Lerp(261.63f, 220.00f, (t - 0.15f) / 0.15f);
                }
                else
                {
                    freq = Mathf.Lerp(196.00f, 65.00f, (t - 0.30f) / (duration - 0.30f));
                }

                phase = AdvancePhase(phase, freq);

                float rawNoise = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpNoise += 0.14f * (rawNoise - lpNoise);

                float toneEnv = Mathf.Exp(-t * 3.8f);
                float noiseEnv = Mathf.Exp(-t * 14f);

                samples[i] = toneEnv * (0.55f * Triangle(phase) + 0.45f * SoftSquare(phase))
                           + noiseEnv * 0.30f * lpNoise;
            }

            return samples;
        }

        // Crisp two-tone wooden signal (A4 -> D5) meaning "heading out, stay alive."
        private static float[] GenerateLeave(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float freq;
                float env;

                if (t < 0.11f)
                {
                    freq = 440.00f;
                    env = Mathf.Exp(-t * 10f);
                }
                else
                {
                    float localT = t - 0.11f;
                    freq = Mathf.Lerp(493.88f, 587.33f, Mathf.Clamp01(localT / 0.025f));
                    env = Mathf.Exp(-localT * 11f);
                }

                phase = AdvancePhase(phase, freq);
                samples[i] = env * (0.60f * Triangle(phase) + 0.40f * Sine(phase));
            }

            return samples;
        }

        // Warm 4-note overlapping C-major arpeggio (C5-E5-G5-C6) for safe return.
        private static float[] GenerateExtractSuccess(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];

            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float[] starts = { 0.00f, 0.075f, 0.15f, 0.225f };
            float[] decays = { 8.5f, 8.5f, 7.5f, 4.5f };
            float[] phases = new float[notes.Length];
            float shimmerPhase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float sum = 0f;

                for (int n = 0; n < notes.Length; n++)
                {
                    if (t < starts[n]) continue;
                    float localT = t - starts[n];
                    phases[n] = AdvancePhase(phases[n], notes[n]);

                    float env = Mathf.Exp(-localT * decays[n]);
                    float noteGain = n == notes.Length - 1 ? 0.55f : 0.40f;
                    sum += noteGain * env * (0.60f * Triangle(phases[n]) + 0.40f * Sine(phases[n]));
                }

                if (t >= starts[3])
                {
                    float localT = t - starts[3];
                    shimmerPhase = AdvancePhase(shimmerPhase, 1567.98f);
                    sum += 0.16f * Mathf.Exp(-localT * 6.5f) * Sine(shimmerPhase);
                }

                samples[i] = sum;
            }

            return samples;
        }

        // Snappy tactile wood-pop click for menu buttons.
        private static float[] GenerateButtonClick(float duration)
        {
            int count = Mathf.CeilToInt(duration * SampleRate);
            float[] samples = new float[count];
            var rng = new System.Random(7);
            float phase = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / SampleRate;
                float norm = (float)i / count;

                float freq = Mathf.Lerp(540f, 220f, norm);
                phase = AdvancePhase(phase, freq);

                float pop = Mathf.Exp(-t * 65f) * (0.75f * Sine(phase) + 0.25f * Triangle(phase));
                float tick = t < 0.008f
                    ? Mathf.Exp(-t * 400f) * 0.35f * (float)(rng.NextDouble() * 2.0 - 1.0)
                    : 0f;

                samples[i] = pop + tick;
            }

            return samples;
        }

        private static float AdvancePhase(float phase, float freq)
        {
            phase += freq / SampleRate;
            return phase - Mathf.Floor(phase);
        }

        private static float Sine(float phase) => Mathf.Sin(phase * Mathf.PI * 2f);

        private static float Triangle(float phase) => 1f - 4f * Mathf.Abs(phase - 0.5f);

        private static float SoftSquare(float phase) => Mathf.Clamp(Mathf.Sin(phase * Mathf.PI * 2f) * 2.5f, -1f, 1f);

        private static void WriteWav(string fullPath, float[] samples, float targetPeak)
        {
            ApplyEdgeFade(samples, 0.003f);
            Normalize(samples, targetPeak);

            int dataSize = samples.Length * 2;
            using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(fs))
            {
                writer.Write(Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + dataSize);
                writer.Write(Encoding.ASCII.GetBytes("WAVE"));
                writer.Write(Encoding.ASCII.GetBytes("fmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(SampleRate);
                writer.Write(SampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(Encoding.ASCII.GetBytes("data"));
                writer.Write(dataSize);

                for (int i = 0; i < samples.Length; i++)
                {
                    short pcm = (short)Mathf.RoundToInt(Mathf.Clamp(samples[i], -1f, 1f) * 32767f);
                    writer.Write(pcm);
                }
            }
        }

        private static void ApplyEdgeFade(float[] samples, float fadeSeconds)
        {
            int fadeSamples = Mathf.Min(Mathf.CeilToInt(fadeSeconds * SampleRate), samples.Length / 2);
            for (int i = 0; i < fadeSamples; i++)
            {
                float gain = (float)i / fadeSamples;
                samples[i] *= gain;
                samples[samples.Length - 1 - i] *= gain;
            }
        }

        private static void Normalize(float[] samples, float targetPeak)
        {
            float maxAbs = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float abs = Mathf.Abs(samples[i]);
                if (abs > maxAbs) maxAbs = abs;
            }

            if (maxAbs <= 0.0001f) return;
            float scale = targetPeak / maxAbs;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] *= scale;
            }
        }
    }
}