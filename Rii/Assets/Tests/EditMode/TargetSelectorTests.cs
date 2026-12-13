using System.Collections.Generic;
using NUnit.Framework;
using Rii.Combat;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class TargetSelectorTests
    {
        private const float Range = 3f;

        private sealed class Target : ITargetable
        {
            public Target(float x, float y, float remaining, bool alive = true)
            {
                Position = new Vector2(x, y);
                RemainingPathLength = remaining;
                IsAlive = alive;
            }

            public Vector2 Position { get; }
            public float RemainingPathLength { get; }
            public bool IsAlive { get; }
        }

        private static Target Pick(params Target[] targets) =>
            TargetSelector.ClosestToCore(Vector2.zero, Range, targets);

        [Test]
        public void PicksLeastRemainingPath_NotNearest()
        {
            var nearest = new Target(1f, 0f, 10f);
            var leader = new Target(2.5f, 0f, 4f);

            Assert.That(Pick(nearest, leader), Is.SameAs(leader));
        }

        [Test]
        public void IgnoresOutOfRange()
        {
            var inside = new Target(1f, 0f, 10f);
            var outside = new Target(3.01f, 0f, 1f);

            Assert.That(Pick(outside, inside), Is.SameAs(inside));
        }

        [Test]
        public void RangeBoundary_Inclusive()
        {
            var edge = new Target(3f, 0f, 5f);

            Assert.That(Pick(edge), Is.SameAs(edge));
        }

        [Test]
        public void IgnoresDead()
        {
            var dead = new Target(1f, 0f, 1f, alive: false);
            var alive = new Target(2f, 0f, 5f);

            Assert.That(Pick(dead, alive), Is.SameAs(alive));
        }

        [Test]
        public void EqualPath_PicksFirst()
        {
            var first = new Target(2f, 0f, 5f);
            var second = new Target(1f, 0f, 5f);

            Assert.That(Pick(first, second), Is.SameAs(first));
        }

        [Test]
        public void NoCandidates_Null() => Assert.That(Pick(), Is.Null);

        [Test]
        public void InRadius_IncludesBoundary()
        {
            var center = new Target(0f, 0f, 5f);
            var edge = new Target(1.5f, 0f, 5f);
            var outside = new Target(1.51f, 0f, 5f);

            Assert.That(Around(1.5f, center, edge, outside), Is.EqualTo(new[] { center, edge }));
        }

        [Test]
        public void InRadius_IgnoresDead()
        {
            var dead = new Target(1f, 0f, 5f, alive: false);

            Assert.That(Around(1.5f, dead), Is.Empty);
        }

        [Test]
        public void InRadius_ReplacesPreviousResult()
        {
            var result = new List<Target> { new Target(0f, 0f, 1f) };

            TargetSelector.InRadius(Vector2.zero, 1f, new Target[0], result);

            Assert.That(result, Is.Empty);
        }

        private static List<Target> Around(float radius, params Target[] targets)
        {
            var result = new List<Target>();
            TargetSelector.InRadius(Vector2.zero, radius, targets, result);
            return result;
        }
    }
}
