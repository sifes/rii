using NUnit.Framework;
using Rii.Session;

namespace Rii.Tests
{
    public sealed class GameSpeedTests
    {
        [Test]
        public void Start_IsNormal()
        {
            var speed = new GameSpeed();

            Assert.That(speed.Scale, Is.EqualTo(1f));
            Assert.That(speed.IsFast, Is.False);
            Assert.That(speed.IsPaused, Is.False);
        }

        [Test]
        public void Fast_Doubles_SecondToggleReturnsNormal()
        {
            var speed = new GameSpeed();

            speed.ToggleFast();
            Assert.That(speed.Scale, Is.EqualTo(2f));

            speed.ToggleFast();
            Assert.That(speed.Scale, Is.EqualTo(1f));
        }

        [Test]
        public void Pause_ZeroEvenWhenFast()
        {
            var speed = new GameSpeed();
            speed.ToggleFast();

            speed.SetPaused(true);

            Assert.That(speed.Scale, Is.Zero);
        }

        [Test]
        public void Resume_KeepsFast()
        {
            var speed = new GameSpeed();
            speed.ToggleFast();
            speed.SetPaused(true);

            speed.SetPaused(false);

            Assert.That(speed.Scale, Is.EqualTo(2f));
        }

        [Test]
        public void Changed_OnlyWhenSomethingChanges()
        {
            var speed = new GameSpeed();
            var changes = 0;
            speed.Changed += () => changes++;

            speed.SetPaused(false);
            Assert.That(changes, Is.Zero);

            speed.SetPaused(true);
            speed.SetPaused(true);
            speed.ToggleFast();
            Assert.That(changes, Is.EqualTo(2));
        }
    }
}
