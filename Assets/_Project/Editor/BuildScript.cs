using UnityEditor;
using UnityEngine;

// Сборка игры одной кнопкой: меню Build → Windows.
// Можно запустить и без открытого редактора:
// Unity.exe -batchmode -quit -projectPath <папка> -executeMethod BuildScript.BuildWindows
public static class BuildScript
{
    [MenuItem("Build/Windows")]
    public static void BuildWindows()
    {
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = new[] { "Assets/_Project/Scenes/MainMenu.unity", "Assets/_Project/Scenes/Level01.unity" };
        options.locationPathName = "../Build/HarvestNight.exe";
        options.target = BuildTarget.StandaloneWindows64;

        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("BUILD result=" + report.summary.result);
    }
}
