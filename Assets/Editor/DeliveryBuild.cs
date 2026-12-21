using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class DeliveryBuild
{
    const string Request = "Build.request";
    static DeliveryBuild() { EditorApplication.update += Tick; }

    static void Tick()
    {
        if (!File.Exists(Request) || EditorApplication.isPlayingOrWillChangePlaymode ||
            EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        File.Move(Request, Request + "." + DateTime.UtcNow.Ticks + ".done");
        try
        {
            Directory.CreateDirectory("Builds/Windows");
            PlayerSettings.colorSpace = ColorSpace.Linear;
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { "Assets/Scenes/Collector.unity" },
                locationPathName = "Builds/Windows/CrystalCollector.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            File.WriteAllText("Builds/Windows/BuildResult.txt", result.summary.result + "\n" + result.summary.totalSize);
            Debug.Log("Collector Windows build: " + result.summary.result);
        }
        catch (Exception e)
        {
            File.WriteAllText("Builds/Windows/BuildResult.txt", e.ToString());
            Debug.LogException(e);
        }
    }
}
