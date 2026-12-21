using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class CollectorBuild
{
    [MenuItem("Crystal Collector/Build Windows")]
    public static void Windows(){Build(BuildTarget.StandaloneWindows64,"Builds/Windows/CrystalCollector.exe");}
    [MenuItem("Crystal Collector/Build WebGL")]
    public static void Web(){Build(BuildTarget.WebGL,"Builds/WebGL");}
    static void Build(BuildTarget target,string path)
    {
        PlayerSettings.colorSpace=ColorSpace.Linear;
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{"Assets/Scenes/Collector.unity"},locationPathName=path,
            target=target,options=BuildOptions.None
        });
        Debug.Log("Build result: "+report.summary.result);
    }
}
