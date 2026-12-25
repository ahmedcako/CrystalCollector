using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class CourseBuild
{
    static CourseBuild() { EditorApplication.update += Tick; }

    static void Tick()
    {
        const string request = "CourseBuild.request";
        if (!File.Exists(request) || EditorApplication.isCompiling ||
            EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var mode = File.ReadAllText(request).Trim();
        File.Move(request, request + "." + DateTime.UtcNow.Ticks + ".done");
        try
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            if (mode == "WebGL")
            {
                Directory.CreateDirectory("Builds/WebGL-Course");
                var webOnly = Build(BuildTarget.WebGL, "Builds/WebGL-Course");
                File.WriteAllText("CourseBuild.result", "WebGL: " + webOnly);
                return;
            }
            Directory.CreateDirectory("Builds/Windows-Course");
            var windows = Build(BuildTarget.StandaloneWindows64, "Builds/Windows-Course/CrystalCollector.exe");
            File.WriteAllText("CourseBuild.result", "Windows: " + windows);
            Directory.CreateDirectory("Builds/WebGL-Course");
            var web = Build(BuildTarget.WebGL, "Builds/WebGL-Course");
            File.WriteAllText("CourseBuild.result", "Windows: " + windows + "\nWebGL: " + web);
        }
        catch (Exception e) { File.WriteAllText("CourseBuild.result", e.ToString()); Debug.LogException(e); }
    }

    static BuildResult Build(BuildTarget target, string path)
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/Collector.unity" },
            locationPathName = path,
            target = target,
            options = BuildOptions.None
        });
        Debug.Log("Course build " + target + ": " + report.summary.result);
        return report.summary.result;
    }
}
