using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Rii.EditorTools
{
    /// <summary>
    /// Після кожного запуску Test Runner пише підсумок у Logs/rii-tests-editmode.txt
    /// або Logs/rii-tests-playmode.txt: скільки тестів пройшло і що саме впало.
    /// </summary>
    [InitializeOnLoad]
    internal static class TestReportWriter
    {
        private const string LogDirectory = "Logs";
        private const int StackLinesToKeep = 4;

        private static readonly TestRunnerApi Api;

        static TestReportWriter()
        {
            Api = ScriptableObject.CreateInstance<TestRunnerApi>();
            Api.hideFlags = HideFlags.HideAndDontSave;
            Api.RegisterCallbacks(new ReportCallbacks());
        }

        private sealed class ReportCallbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }

            public void TestStarted(ITestAdaptor test) { }

            public void TestFinished(ITestResultAdaptor result) { }

            public void RunFinished(ITestResultAdaptor result)
            {
                var tests = new List<ITestResultAdaptor>();
                CollectTests(result, tests);

                int passed = 0, failed = 0, skipped = 0, inconclusive = 0;
                var failures = new List<ITestResultAdaptor>();
                foreach (var test in tests)
                {
                    switch (test.TestStatus)
                    {
                        case TestStatus.Passed: passed++; break;
                        case TestStatus.Failed: failed++; failures.Add(test); break;
                        case TestStatus.Skipped: skipped++; break;
                        default: inconclusive++; break;
                    }
                }

                var mode = result.Test.TestMode == TestMode.PlayMode ? "PlayMode" : "EditMode";
                var report = new StringBuilder()
                    .AppendLine($"Режим: {mode}")
                    .AppendLine($"Час: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
                    .AppendLine($"Підсумок: пройдено {passed}, провалено {failed}, пропущено {skipped}, непевних {inconclusive} (усього {tests.Count}, {result.Duration:0.00} с)");

                if (failures.Count > 0)
                {
                    report.AppendLine().AppendLine("ПРОВАЛЕНО:");
                    foreach (var failure in failures)
                    {
                        report.AppendLine($"- {failure.Test.FullName}");
                        report.AppendLine(Indent(failure.Message, int.MaxValue));
                        report.AppendLine(Indent(failure.StackTrace, StackLinesToKeep));
                    }
                }

                Directory.CreateDirectory(LogDirectory);
                var path = Path.Combine(LogDirectory, $"rii-tests-{mode.ToLowerInvariant()}.txt");
                File.WriteAllText(path, report.ToString());
            }
        }

        private static void CollectTests(ITestResultAdaptor node, List<ITestResultAdaptor> tests)
        {
            if (!node.Test.IsSuite)
            {
                tests.Add(node);
                return;
            }

            foreach (var child in node.Children)
                CollectTests(child, tests);
        }

        private static string Indent(string text, int maxLines)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "    (порожньо)";

            var lines = text.Trim().Split('\n');
            var builder = new StringBuilder();
            for (var i = 0; i < lines.Length && i < maxLines; i++)
            {
                if (i > 0)
                    builder.AppendLine();
                builder.Append("    ").Append(lines[i].TrimEnd('\r'));
            }
            return builder.ToString();
        }
    }
}
