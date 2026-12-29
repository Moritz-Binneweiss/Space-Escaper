using NUnit.Framework;
using UnityEngine;

namespace SpaceEscaper.Tests
{
    // Android rounds the target down to a rate that shows each frame for the same number of refreshes, so a target of
    // 60 ends up at 45 on a display with 90 Hz.
    public class FrameRateTests
    {
        // In seconds.
        private const float k_LongestStep = 0.1f;

        [TestCase(60, new[] { 60f })]
        [TestCase(60, new[] { 59.94f })]
        [TestCase(60, new[] { 60f, 120f })]
        [TestCase(60, new[] { 120.00001f, 60.000004f })]
        [TestCase(60, new[] { 24f, 30f, 60f, 120f, 240f })]
        [TestCase(60, new float[0])]
        [TestCase(90, new[] { 60f, 90f })]
        [TestCase(90, new[] { 60f, 90f, 120f })]
        [TestCase(90, new[] { 60f, 144f })]
        [TestCase(90, new[] { 90f })]
        public void TheTargetFitsTheDisplay(int target, float[] displayRates)
        {
            Assert.That(FrameRate.GetTarget(displayRates), Is.EqualTo(target));
        }

        // Whatever rate the display ends up at, the game shows at least 60 frames per second.
        [TestCase(new[] { 60f, 90f })]
        [TestCase(new[] { 60f, 120f })]
        [TestCase(new[] { 60f, 90f, 120f })]
        [TestCase(new[] { 60f, 120f, 144f })]
        [TestCase(new[] { 60f, 165f })]
        [TestCase(new[] { 90f })]
        public void NoRateOfTheDisplayLeavesLessThan60(float[] displayRates)
        {
            int target = FrameRate.GetTarget(displayRates);
            foreach (float rate in displayRates)
            {
                int refreshes = 1;
                while (rate / refreshes > target)
                {
                    refreshes++;
                }

                Assert.That(rate / refreshes, Is.AtLeast(60f), $"At {rate} Hz");
            }
        }

        // The wish is one of the rates of the display, to the last digit: before Android 14 any other is ignored.
        [TestCase(60f, new[] { 60f, 90f })]
        [TestCase(60f, new[] { 1f, 60f, 90f, 120f })]
        [TestCase(59.94f, new[] { 90f, 59.94f })]
        [TestCase(60.000004f, new[] { 48f, 60.000004f, 90f, 120.00001f })]
        [TestCase(120f, new[] { 120f, 144f })]
        [TestCase(0f, new[] { 60f, 120f })]
        [TestCase(0f, new[] { 90f })]
        [TestCase(0f, new float[0])]
        public void TheGameAsksForARateThatShows60Evenly(float wish, float[] displayRates)
        {
            Assert.That(FrameRate.GetWish(displayRates), Is.EqualTo(wish));
        }

        // When the phone stalls for a moment, the ship flies on from about where the player last saw it. With the third
        // of a second that Unity allows by default, it would jump by up to 12 units.
        [Test]
        public void AStallMovesTheShipOnlyALittle()
        {
            Assert.That(Time.maximumDeltaTime, Is.LessThanOrEqualTo(k_LongestStep));
        }
    }
}
