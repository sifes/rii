using System;
using System.IO;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace Rii.EditorTools
{
    /// <summary>
    /// Дублює Console у файли в Logs/, щоб стан консолі можна було перевірити поза редактором.
    /// rii-console.log — повідомлення Console; очищається при вході в Play mode.
    /// rii-compile.log — помилки й попередження компілятора з останньої компіляції.
    /// </summary>
    [InitializeOnLoad]
    internal static class ConsoleMirror
    {
        private const string LogDirectory = "Logs";
        private const int StackLinesToKeep = 4;

        private static readonly string ConsoleLogPath = Path.Combine(LogDirectory, "rii-console.log");
        private static readonly string CompileLogPath = Path.Combine(LogDirectory, "rii-compile.log");
        private static readonly object FileLock = new object();

        private static int _compileErrors;
        private static int _compileWarnings;

        static ConsoleMirror()
        {
            Directory.CreateDirectory(LogDirectory);

            Application.logMessageReceivedThreaded -= OnLogMessage;
            Application.logMessageReceivedThreaded += OnLogMessage;
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            CompilationPipeline.compilationStarted -= OnCompilationStarted;
            CompilationPipeline.compilationStarted += OnCompilationStarted;
            CompilationPipeline.assemblyCompilationFinished -= OnAssemblyCompiled;
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompiled;
            CompilationPipeline.compilationFinished -= OnCompilationFinished;
            CompilationPipeline.compilationFinished += OnCompilationFinished;

            Append(ConsoleLogPath, "--- скрипти перезавантажено ---");
        }

        private static void OnLogMessage(string message, string stackTrace, LogType type)
        {
            var line = $"{type}: {message}";
            var needsStack = type is LogType.Error or LogType.Exception or LogType.Assert;
            if (needsStack && !string.IsNullOrWhiteSpace(stackTrace))
                line += Environment.NewLine + FirstLines(stackTrace, StackLinesToKeep);

            Append(ConsoleLogPath, line);
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            switch (change)
            {
                case PlayModeStateChange.ExitingEditMode:
                    Overwrite(ConsoleLogPath, "--- вхід у Play mode ---");
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    Append(ConsoleLogPath, "--- вихід із Play mode ---");
                    break;
            }
        }

        private static void OnCompilationStarted(object context)
        {
            _compileErrors = 0;
            _compileWarnings = 0;
            Overwrite(CompileLogPath, "--- компіляція почалась ---");
        }

        private static void OnAssemblyCompiled(string assemblyPath, CompilerMessage[] messages)
        {
            foreach (var message in messages)
            {
                if (message.type == CompilerMessageType.Error)
                    _compileErrors++;
                else if (message.type == CompilerMessageType.Warning)
                    _compileWarnings++;
                else
                    continue;

                Append(CompileLogPath, $"{message.type}: {message.message}");
            }
        }

        private static void OnCompilationFinished(object context)
        {
            Append(CompileLogPath, $"--- компіляція завершена: помилок {_compileErrors}, попереджень {_compileWarnings} ---");
        }

        private static string FirstLines(string text, int count)
        {
            var lines = text.Split('\n');
            var kept = Math.Min(count, lines.Length);
            var result = new string[kept];
            for (var i = 0; i < kept; i++)
                result[i] = "    " + lines[i].TrimEnd('\r');
            return string.Join(Environment.NewLine, result);
        }

        private static void Overwrite(string path, string line)
        {
            lock (FileLock)
                File.WriteAllText(path, Stamp(line) + Environment.NewLine);
        }

        private static void Append(string path, string line)
        {
            lock (FileLock)
                File.AppendAllText(path, Stamp(line) + Environment.NewLine);
        }

        private static string Stamp(string line) => $"[{DateTime.Now:HH:mm:ss.fff}] {line}";
    }
}
