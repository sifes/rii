using System;
using System.Linq;
using Rii.Game.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Rii.EditorTools
{
    /// <summary>
    /// Меню «Rii → Зібрати ассети інтерфейсу»: статичні атласи шрифту Exo 2 і UiTheme.
    /// Щоб додати літери, допиши їх у <see cref="Characters"/> і запусти меню ще раз.
    /// </summary>
    public static class UiAssetsBuilder
    {
        private const string ThemePath = "Assets/Data/UiTheme.asset";
        private const string FontFolder = "Assets/Fonts/";
        private const int SamplingSize = 64;
        private const int AtlasPadding = 7;
        private const int AtlasWidth = 1024;
        private const int AtlasHeight = 2048;

        // Усе, що може показати інтерфейс: ASCII, українська абетка, розділові знаки.
        private static readonly string Characters =
            string.Concat(Enumerable.Range(32, 95).Select(code => (char)code)) +
            "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ" +
            "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя" +
            " ×—–’«»…№";

        [MenuItem("Rii/Зібрати ассети інтерфейсу")]
        public static void Build()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<UiTheme>();
                AssetDatabase.CreateAsset(theme, ThemePath);
            }

            theme.SetFonts(BuildFont("Exo2-Regular"), BuildFont("Exo2-Bold"));
            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();
            Debug.Log($"Rii: ассети інтерфейсу зібрано — {ThemePath}");
        }

        /// <summary>Наявна тема або щойно зібрана, якщо її ще немає.</summary>
        public static UiTheme LoadOrBuild()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
            if (theme != null && theme.IsComplete)
                return theme;

            Build();
            return AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);
        }

        private static TMP_FontAsset BuildFont(string name)
        {
            var source = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + name + ".ttf");
            if (source == null)
                throw new InvalidOperationException($"Немає шрифту {FontFolder}{name}.ttf");

            var font = TMP_FontAsset.CreateFontAsset(source, SamplingSize, AtlasPadding, GlyphRenderMode.SDFAA,
                AtlasWidth, AtlasHeight, AtlasPopulationMode.Dynamic, enableMultiAtlasSupport: false);
            if (!font.TryAddCharacters(Characters, out var missing))
                throw new InvalidOperationException($"У {name} немає літер або вони не вмістилися: «{missing}»");

            // Атлас готовий, у грі він не доповнюється.
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            font.name = name + " SDF";
            font.material.name = name + " SDF Material";
            font.atlasTexture.name = name + " SDF Atlas";

            var path = $"{FontFolder}{name} SDF.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(font, path);
            AssetDatabase.AddObjectToAsset(font.material, font);
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        }
    }
}
