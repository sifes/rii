using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Повний екран або вікно. Вибір між запусками пам'ятає сам Unity;
    /// у редакторі перемикання нічого не змінює.
    /// </summary>
    public static class DisplayMode
    {
        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;

        public static bool IsFullScreen => Screen.fullScreen;

        public static void SetFullScreen(bool isFullScreen)
        {
            if (isFullScreen)
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            else
                Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
        }
    }
}
