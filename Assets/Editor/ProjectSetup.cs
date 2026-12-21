using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ProjectSetup
{
    [MenuItem("Crystal Collector/Create scene")]
    public static void Create()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Main Camera");camera.tag="MainCamera";camera.AddComponent<Camera>();camera.AddComponent<AudioListener>();
        new GameObject("Crystal Game").AddComponent<CrystalGame>();
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Collector.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Collector.unity",true)};
        AssetDatabase.SaveAssets();
    }
}
