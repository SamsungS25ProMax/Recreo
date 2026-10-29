using System;
using NUnit.Framework;
using Recreo.Core;

namespace Recreo.Tests
{
    public class EaseTests
    {
        static readonly Func<float, float>[] Curves = { Ease.Linear, Ease.OutQuad, Ease.OutCubic, Ease.InCubic, Ease.OutBack };

        [Test]
        public void EveryCurve_StartsAtZero_AndEndsAtOne()
        {
            foreach (var curve in Curves)
            {
                Assert.AreEqual(0f, curve(0f), 0.0001f, curve.Method.Name);
                Assert.AreEqual(1f, curve(1f), 0.0001f, curve.Method.Name);
            }
        }

        [Test]
        public void OutCurves_MoveFasterAtTheStart_ThanLinear()
        {
            Assert.Greater(Ease.OutQuad(0.25f), 0.25f);
            Assert.Greater(Ease.OutCubic(0.25f), Ease.OutQuad(0.25f));
        }

        [Test]
        public void InCubic_MovesSlowerAtTheStart_ThanLinear()
        {
            Assert.Less(Ease.InCubic(0.25f), 0.25f);
        }

        [Test]
        public void OutBack_OvershootsThenSettles()
        {
            var peak = 0f;
            for (var x = 0f; x <= 1f; x += 0.01f) peak = Math.Max(peak, Ease.OutBack(x));

            Assert.Greater(peak, 1.05f, "should overshoot the end a little");
            Assert.Less(peak, 1.15f, "the overshoot stays small");
        }
    }
}
