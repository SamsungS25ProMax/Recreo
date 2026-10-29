using System;
using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Gameplay;
using UnityEngine;

namespace Recreo.Tests
{
    public class SpawnPositionsTests
    {
        static readonly Rect Area = Rect.MinMaxRect(-800f, -200f, 800f, 250f);
        static readonly Rect Banner = Rect.MinMaxRect(250f, 0f, 800f, 250f);

        [Test]
        public void Point_IsInsideTheArea()
        {
            var random = new System.Random(1);
            for (var i = 0; i < 200; i++)
            {
                var p = SpawnPositions.Pick(Area, Array.Empty<Rect>(), Array.Empty<Vector2>(), 0f, random);
                Assert.IsTrue(Area.Contains(p), $"{p} is outside the area.");
            }
        }

        [Test]
        public void Point_StaysOutOfBlockedAreas()
        {
            var random = new System.Random(2);
            for (var i = 0; i < 200; i++)
            {
                var p = SpawnPositions.Pick(Area, new[] { Banner }, Array.Empty<Vector2>(), 0f, random);
                Assert.IsFalse(Banner.Contains(p), $"{p} is on the banner.");
            }
        }

        [Test]
        public void Point_KeepsItsDistanceFromOtherItems_WhenThereIsRoom()
        {
            var random = new System.Random(3);
            var taken = new List<Vector2> { new(-400f, 0f), new(0f, 0f) };
            for (var i = 0; i < 100; i++)
            {
                var p = SpawnPositions.Pick(Area, Array.Empty<Rect>(), taken, 230f, random);
                foreach (var t in taken) Assert.GreaterOrEqual(Vector2.Distance(p, t), 230f);
            }
        }

        [Test]
        public void Crowded_ReturnsAPointInsideTheArea()
        {
            var tiny = Rect.MinMaxRect(0f, 0f, 10f, 10f);
            var p = SpawnPositions.Pick(tiny, Array.Empty<Rect>(), new[] { new Vector2(5f, 5f) }, 1000f, new System.Random(4));

            Assert.IsTrue(tiny.Contains(p));
        }
    }
}
