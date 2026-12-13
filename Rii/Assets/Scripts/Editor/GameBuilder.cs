using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Rii.EditorTools
{
    /// <summary>Меню «Rii → Зібрати гру для Windows»: складає гру в папку Builds/Windows.</summary>
    public static class GameBuilder
    {
        private const string OutputPath = "Builds/Windows/Rii.exe";

        [MenuItem("Rii/Зібрати гру для Windows")]
        public static void BuildWindows()
        {
            var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, OutputPath,
                BuildTarget.StandaloneWindows64, BuildOptions.None);

            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Гру не зібрано: {summary.result}, помилок {summary.totalErrors}");

            Debug.Log($"Rii: гру зібрано — {OutputPath}, попереджень {summary.totalWarnings}");
        }
    }
}
