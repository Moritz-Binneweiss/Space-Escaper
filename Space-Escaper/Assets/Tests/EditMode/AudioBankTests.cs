using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    public class AudioBankTests
    {
        private const string k_ClassicBankPath = "Assets/Audio/ClassicBank.asset";
        private const string k_NewBankPath = "Assets/Audio/NewBank.asset";
        private const int k_EffectSampleRate = 22050;
        private const float k_EffectQuality = 0.6f;
        private const float k_QualityTolerance = 0.001f;

        // An empty slot plays the sound of 2020 instead or stays silent, so it is easy to miss.
        [Test]
        public void TheNewBankHasEverySound()
        {
            List<string> emptySlots = new List<string>();
            foreach (KeyValuePair<string, AudioClip> sound in GetSounds(LoadBank(k_NewBankPath)))
            {
                if (sound.Value == null)
                {
                    emptySlots.Add(sound.Key);
                }
            }

            Assert.That(emptySlots, Is.Empty);
        }

        // They take turns, so with a single one or the same one twice a lane change would sound like the last.
        [Test]
        public void LaneChangesHaveVariants()
        {
            IReadOnlyList<AudioClip> variants = LoadBank(k_NewBankPath).LaneChanges;
            Assert.That(variants.Count, Is.GreaterThan(1));
            Assert.That(variants, Is.Unique);
        }

        // A new WAV comes in at its full rate and quality. Sound effects lie uncompressed in memory, so it takes twice
        // the room there.
        [TestCase(k_ClassicBankPath)]
        [TestCase(k_NewBankPath)]
        public void SoundEffectsAreImportedSmall(string bankPath)
        {
            List<string> problems = new List<string>();
            foreach (AudioClip clip in GetEffects(LoadBank(bankPath)))
            {
                AudioImporterSampleSettings settings = GetImporter(clip).defaultSampleSettings;
                if (settings.loadType != AudioClipLoadType.DecompressOnLoad)
                {
                    problems.Add(clip.name + " has load type " + settings.loadType);
                }

                if (clip.frequency > k_EffectSampleRate)
                {
                    problems.Add(clip.name + " has " + clip.frequency + " Hz");
                }

                if (settings.compressionFormat != AudioCompressionFormat.Vorbis
                    || settings.quality > k_EffectQuality + k_QualityTolerance)
                {
                    problems.Add(clip.name + " has " + settings.compressionFormat + " " + settings.quality);
                }
            }

            Assert.That(problems, Is.Empty);
        }

        // Otherwise each one loads as it first plays, and the frame of that coin or crash waits for it. The classic
        // ones stay out of memory until someone switches to them.
        [Test]
        public void NewSoundEffectsAreLoadedBeforeTheyPlay()
        {
            List<string> lateClips = new List<string>();
            foreach (AudioClip clip in GetEffects(LoadBank(k_NewBankPath)))
            {
                if (!GetImporter(clip).defaultSampleSettings.preloadAudioData)
                {
                    lateClips.Add(clip.name);
                }
            }

            Assert.That(lateClips, Is.Empty);
        }

        [TestCase(k_ClassicBankPath)]
        [TestCase(k_NewBankPath)]
        public void MusicIsStreamed(string bankPath)
        {
            AudioBank bank = LoadBank(bankPath);
            foreach (AudioClip track in new[] { bank.MenuMusic, bank.GameMusic })
            {
                AudioImporter importer = GetImporter(track);
                AudioClipLoadType loadType = importer.defaultSampleSettings.loadType;
                Assert.That(loadType, Is.EqualTo(AudioClipLoadType.Streaming), track.name);
                Assert.That(importer.loadInBackground, Is.True, track.name);
            }
        }

        private static AudioBank LoadBank(string path)
        {
            AudioBank bank = AssetDatabase.LoadAssetAtPath<AudioBank>(path);
            Assert.That(bank, Is.Not.Null, path);
            return bank;
        }

        // Every slot with its sound, a slot with variants once per variant. An empty one has none.
        private static IEnumerable<KeyValuePair<string, AudioClip>> GetSounds(AudioBank bank)
        {
            foreach (PropertyInfo property in typeof(AudioBank).GetProperties())
            {
                if (property.PropertyType == typeof(AudioClip))
                {
                    yield return new KeyValuePair<string, AudioClip>(property.Name, (AudioClip)property.GetValue(bank));
                }
                else if (property.GetValue(bank) is IReadOnlyList<AudioClip> variants)
                {
                    for (int i = 0; i < Mathf.Max(1, variants.Count); i++)
                    {
                        AudioClip variant = i < variants.Count ? variants[i] : null;
                        yield return new KeyValuePair<string, AudioClip>(property.Name, variant);
                    }
                }
            }
        }

        // Two slots can hold the same clip, and empty ones play the clip of the other bank.
        private static HashSet<AudioClip> GetEffects(AudioBank bank)
        {
            HashSet<AudioClip> effects = new HashSet<AudioClip>();
            foreach (KeyValuePair<string, AudioClip> sound in GetSounds(bank))
            {
                AudioClip clip = sound.Value;
                if (clip != null && clip != bank.MenuMusic && clip != bank.GameMusic)
                {
                    effects.Add(clip);
                }
            }

            return effects;
        }

        private static AudioImporter GetImporter(AudioClip clip)
        {
            return (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
        }
    }
}
