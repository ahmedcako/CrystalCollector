using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[InitializeOnLoad]
public static class CourseSceneSetup
{
    const string Request = "CourseSetup.request";
    const string ScenePath = "Assets/Scenes/Collector.unity";
    const string ProfilePath = "Assets/Resources/CollectorPostProfile.asset";

    static CourseSceneSetup() { EditorApplication.update += Tick; }

    static void Tick()
    {
        if (!File.Exists(Request) || EditorApplication.isCompiling ||
            EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Move(Request, Request + "." + DateTime.UtcNow.Ticks + ".done");
        try { Prepare(); File.WriteAllText("CourseSetup.result", "Success"); }
        catch (Exception e) { File.WriteAllText("CourseSetup.result", e.ToString()); Debug.LogException(e); }
    }

    [MenuItem("Crystal Collector/Prepare lighting and post processing")]
    public static void Prepare()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var camera = UnityEngine.Object.FindFirstObjectByType<Camera>();
        if (!camera)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }
        var resources = AssetDatabase.LoadAssetAtPath<PostProcessResources>(
            "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset");
        if (!resources) throw new InvalidOperationException("Post Processing resources not found.");

        var layer = camera.GetComponent<PostProcessLayer>();
        if (!layer) layer = camera.gameObject.AddComponent<PostProcessLayer>();
        layer.Init(resources);
        layer.volumeTrigger = camera.transform;
        layer.volumeLayer = 1;
        layer.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
        camera.allowHDR = true;

        var profile = AssetDatabase.LoadAssetAtPath<PostProcessProfile>(ProfilePath);
        if (!profile)
        {
            profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
            var grading = profile.AddSettings<ColorGrading>();
            grading.enabled.Override(true);
            grading.gradingMode.Override(GradingMode.HighDefinitionRange);
            grading.tonemapper.Override(Tonemapper.Neutral);
            AssetDatabase.AddObjectToAsset(grading, profile);
            var vignette = profile.AddSettings<Vignette>();
            vignette.enabled.Override(true);
            vignette.intensity.Override(.17f);
            vignette.smoothness.Override(.45f);
            AssetDatabase.AddObjectToAsset(vignette, profile);
            EditorUtility.SetDirty(profile);
        }
        var volumeObject = GameObject.Find("Global post processing");
        if (!volumeObject) volumeObject = new GameObject("Global post processing");
        var volume = volumeObject.GetComponent<PostProcessVolume>();
        if (!volume) volume = volumeObject.AddComponent<PostProcessVolume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;

        if (!GameObject.Find("Baked probe grid"))
        {
            var grid = new GameObject("Baked probe grid");
            var probes = grid.AddComponent<LightProbeGroup>();
            var points = new System.Collections.Generic.List<Vector3>();
            for (int y = 0; y < 2; y++)
                for (int z = -8; z <= 8; z += 4)
                    for (int x = -8; x <= 8; x += 4)
                        points.Add(new Vector3(x, 1 + y * 3, z));
            probes.probePositions = points.ToArray();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Bake floor proxy";
            floor.transform.position = new Vector3(0, -.25f, 0);
            floor.transform.localScale = new Vector3(20, .1f, 20);
            GameObjectUtility.SetStaticEditorFlags(floor, StaticEditorFlags.ContributeGI);
            floor.AddComponent<BakeProxy>();
            var sun = new GameObject("Baked probe sun");
            sun.transform.rotation = Quaternion.Euler(48, -35, 0);
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = .65f;
            light.lightmapBakeType = LightmapBakeType.Baked;
            sun.AddComponent<BakeProxy>();
        }
        PlayerSettings.colorSpace = ColorSpace.Linear;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        if (!Lightmapping.Bake()) throw new InvalidOperationException("Lighting bake failed.");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }
}
