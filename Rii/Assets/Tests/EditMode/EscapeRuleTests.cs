using NUnit.Framework;
using Rii.Session;

namespace Rii.Tests
{
    public sealed class EscapeRuleTests
    {
        [TestCase(false, false, false, EscapeAction.Pause)]
        [TestCase(false, false, true, EscapeAction.Deselect, Description = "Спершу зняти вибір, потім пауза")]
        [TestCase(false, true, false, EscapeAction.Resume)]
        [TestCase(false, true, true, EscapeAction.Resume, Description = "Вибір вежі переживає паузу")]
        [TestCase(true, true, false, EscapeAction.CloseSettings)]
        [TestCase(true, true, true, EscapeAction.CloseSettings)]
        public void WhilePlaying(bool settingsOpen, bool paused, bool towerSelected, EscapeAction expected) =>
            Assert.That(EscapeRule.Decide(settingsOpen, paused, towerSelected, finished: false), Is.EqualTo(expected));

        [TestCase(false, false, false)]
        [TestCase(false, false, true)]
        [TestCase(true, true, true)]
        public void Finished_None(bool settingsOpen, bool paused, bool towerSelected) =>
            Assert.That(EscapeRule.Decide(settingsOpen, paused, towerSelected, finished: true), Is.EqualTo(EscapeAction.None));
    }
}
