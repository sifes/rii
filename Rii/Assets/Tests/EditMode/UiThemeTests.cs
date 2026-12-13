using System.Linq;
using NUnit.Framework;
using Rii.Game.UI;
using TMPro;
using UnityEditor;

namespace Rii.Tests
{
    /// <summary>Шрифти гри мають показувати весь український текст без запасних шрифтів.</summary>
    public sealed class UiThemeTests
    {
        private const string Letters =
            "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯабвгґдеєжзиіїйклмнопрстуфхцчшщьюя0123456789×—–’«»…№/:%+.,!?()";

        private UiTheme _theme;

        [SetUp]
        public void LoadTheme()
        {
            _theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/Data/UiTheme.asset");
            Assert.That(_theme != null && _theme.IsComplete, Is.True, "Тему не зібрано: меню Rii → Зібрати ассети інтерфейсу");
        }

        [Test]
        public void Fonts_HaveUkrainianLetters()
        {
            AssertHasAll(_theme.Regular);
            AssertHasAll(_theme.Bold);
        }

        [Test]
        public void Fonts_AreStatic_SoGameDoesNotChangeThem()
        {
            Assert.That(_theme.Regular.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static));
            Assert.That(_theme.Bold.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static));
        }

        private static void AssertHasAll(TMP_FontAsset font)
        {
            var missing = new string(Letters.Where(letter => !font.HasCharacter(letter)).ToArray());
            Assert.That(missing, Is.Empty, font.name);
        }
    }
}
