using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SpaceEscaper.Tests
{
    public class RenderPipelineTests
    {
        // Every phone starts in full resolution, and AdaptiveResolution lowers it where it has to. The editor would
        // keep what is left of that in the asset.
        [Test]
        public void TheWorldIsDrawnInFullResolutionWithSmoothEdges()
        {
            SerializedObject pipeline = new SerializedObject(GraphicsSettings.currentRenderPipeline);
            Assert.That(pipeline.FindProperty("m_RenderScale").floatValue, Is.EqualTo(1f));
            Assert.That(pipeline.FindProperty("m_MSAA").intValue, Is.EqualTo(4));
            Assert.That(QualitySettings.antiAliasing, Is.EqualTo(4), "Unity would switch over at the start");
        }
    }
}
