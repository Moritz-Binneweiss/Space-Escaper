using NUnit.Framework;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    // Lets simulated phones draw. A frame takes as long as the slower of graphics chip and processor and then waits for
    // the next refresh of the display. How long the chip takes goes with the number of pixels. Both are given in
    // refreshes.
    public class ResolutionControlTests
    {
        private const float k_Refresh = 1f / 60f;
        private const float k_Minute = 60f;
        private const float k_FewestPixels = 0.7f;
        private const float k_Fast = 0.5f;
        private const float k_Slow = 2f;

        private ResolutionControl m_control;

        // Over the last call of Draw.
        private float m_timeAtFullResolution;
        private int m_changeCount;

        [SetUp]
        public void SetUp()
        {
            m_control = new ResolutionControl();
        }

        [Test]
        public void AFastPhoneKeepsTheFullResolution()
        {
            Draw(k_Minute, k_Fast, k_Fast);
            Assert.That(m_changeCount, Is.Zero);
            Assert.That(m_control.Scale, Is.EqualTo(1f));
        }

        // The chip may stay just as slow as the display allows, with as many pixels as possible.
        [TestCase(1.2f, 0.9f)]
        [TestCase(1.5f, 0.8f)]
        [TestCase(2f, k_FewestPixels)]
        [TestCase(5f, k_FewestPixels)]
        public void ASlowGraphicsChipGetsAsManyPixelsAsItCanDraw(float graphics, float scale)
        {
            Draw(k_Minute, graphics, k_Fast);
            Assert.That(m_control.Scale, Is.EqualTo(scale));
        }

        [Test]
        public void ItHelpsAVerySlowPhoneWithinASecond()
        {
            Draw(0.7f, k_Slow, k_Fast);
            Assert.That(m_control.Scale, Is.EqualTo(k_FewestPixels));
        }

        // With a frame in reserve, frames of one and of two refreshes take turns, and on average they take as long as
        // the chip does. So it finds the right number of pixels right away.
        [TestCase(1.2f, 0.9f)]
        [TestCase(1.5f, 0.8f)]
        public void ItGoesStraightToTheRightScale(float graphics, float scale)
        {
            for (int i = 0; i < 100; i++)
            {
                m_control.AddFrame(graphics * m_control.Scale * m_control.Scale * k_Refresh);
                Assert.That(m_control.Scale, Is.EqualTo(1f).Or.EqualTo(scale));
            }

            Assert.That(m_control.Scale, Is.EqualTo(scale));
        }

        // Fewer pixels do not make its frames shorter, so it only tries them now and then.
        [Test]
        public void ASlowProcessorKeepsTheFullResolution()
        {
            Draw(5f * k_Minute, k_Fast, k_Slow);
            Assert.That(m_changeCount, Is.GreaterThan(0), "It never tried");
            Assert.That(m_control.Scale, Is.EqualTo(1f));
            Assert.That(m_timeAtFullResolution, Is.GreaterThan(4.9f * k_Minute));
        }

        // A tunnel fills the screen with rock for a few seconds.
        [Test]
        public void TheFullResolutionComesBackAfterASlowMoment()
        {
            Draw(5f, k_Slow, k_Fast);
            Assert.That(m_control.Scale, Is.LessThan(1f));
            Draw(0.5f * k_Minute, k_Fast, k_Fast);
            Assert.That(m_control.Scale, Is.EqualTo(1f));
        }

        // It tries more pixels less and less often, so the picture of a phone that cannot draw them settles.
        [Test]
        public void ThePictureSettles()
        {
            Draw(5f * k_Minute, 1.2f, k_Fast);
            Draw(5f * k_Minute, 1.2f, k_Fast);
            Assert.That(m_changeCount, Is.LessThanOrEqualTo(4));
        }

        [Test]
        public void SingleLongFramesChangeNothing()
        {
            for (int i = 0; i < 60; i++)
            {
                Draw(1f, k_Fast, k_Fast);
                Assert.That(m_changeCount, Is.Zero);
                m_control.AddFrame(12f * k_Refresh);
            }

            Assert.That(m_control.Scale, Is.EqualTo(1f));
        }

        // The app was in the background. In that time the phone did not keep up with anything.
        [Test]
        public void ABreakChangesNothing()
        {
            Draw(2f, k_Slow, k_Fast);
            m_control.AddFrame(k_Minute);
            Assert.That(m_control.Scale, Is.EqualTo(k_FewestPixels));
        }

        [Test]
        public void SkippedFramesDoNotCount()
        {
            m_control.Skip(2f);
            Draw(2f, k_Fast, 5f);
            Assert.That(m_changeCount, Is.Zero);
        }

        private void Draw(float seconds, float graphics, float processor)
        {
            m_timeAtFullResolution = 0f;
            m_changeCount = 0;
            for (float time = 0f; time < seconds;)
            {
                float scale = m_control.Scale;
                float work = Mathf.Max(graphics * scale * scale, processor);
                float duration = Mathf.Max(1, Mathf.CeilToInt(work)) * k_Refresh;
                m_control.AddFrame(duration);
                time += duration;
                m_timeAtFullResolution += scale == 1f ? duration : 0f;
                m_changeCount += m_control.Scale == scale ? 0 : 1;
            }
        }
    }
}
