using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SpaceEscaper.Tests
{
    public class EffectTests
    {
        private const string k_ScenePath = "Assets/Scenes/Game.unity";
        private const string k_ClassicLookPath = "Assets/Data/ClassicMode/Resources/ClassicLook.asset";
        private const string k_OldEffectFolder = "Assets/Effects/EffectExamples/Fire & Explosion Effects/";
        private const string k_DepthTextureField = "m_RequireDepthTexture";
        private const string k_ColorProperty = "_BaseColor";
        private const string k_SoftParticles = "_SOFTPARTICLES_ON";
        private const string k_Emission = "_EMISSION";

        // Soft particles fade out where they touch something and need the depth texture for it. The camera does not
        // draw one, to save time. Without it they vanish, like the fire and the dust of 2020 after the switch to URP.
        [Test]
        public void NoEffectNeedsTheDepthTexture()
        {
            SerializedObject pipeline = new SerializedObject(GraphicsSettings.currentRenderPipeline);
            if (pipeline.FindProperty(k_DepthTextureField).boolValue)
            {
                Assert.Pass("The camera draws a depth texture.");
            }

            // The scene does not know what the Classic Mode shows, that is in an asset of its own.
            string[] assets = { k_ScenePath, k_ClassicLookPath };
            List<string> softMaterials = new List<string>();
            int materials = 0;
            foreach (string path in AssetDatabase.GetDependencies(assets))
            {
                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    continue;
                }

                // The distortion of the old explosion is invisible on purpose.
                materials++;
                if (material.IsKeywordEnabled(k_SoftParticles) && material.GetColor(k_ColorProperty).a > 0f)
                {
                    softMaterials.Add(path);
                }
            }

            Assert.That(materials, Is.GreaterThan(0), "The test found no materials.");
            Assert.That(softMaterials, Is.Empty);
        }

        // The switch to URP also took their glow, which turned the fire black.
        [TestCase("Explosion")]
        [TestCase("Dust")]
        public void TheFireAndTheDustOf2020Glow(string materialName)
        {
            string path = k_OldEffectFolder + "Materials/" + materialName + ".mat";
            Assert.That(AssetDatabase.LoadAssetAtPath<Material>(path).IsKeywordEnabled(k_Emission), Is.True);
        }
    }
}
