using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class CapturePlaythrough
{
    const string Request = "Capture.request";
    const string Active = "CollectorCapture.active";
    static double start, next, last;
    static int frame;
    static CrystalGame game;
    static Transform player;
    static IList gems;
    static int target;
    static bool initialized;
    static readonly BindingFlags Fields = BindingFlags.NonPublic | BindingFlags.Instance;

    static CapturePlaythrough()
    {
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += ModeChanged;
    }

    static FieldInfo Field(string name) => typeof(CrystalGame).GetField(name, Fields);

    static void ModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Active, false))
        {
            start = EditorApplication.timeSinceStartup;
            next = start + 2;
            frame = target = 0;
            initialized = false;
        }
        if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(Active, false))
        {
            SessionState.SetBool(Active, false);
            if (File.Exists(Request)) File.Move(Request, Request + "." + DateTime.UtcNow.Ticks + ".done");
        }
    }

    static void Tick()
    {
        if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (!EditorApplication.isPlaying)
        {
            if (SessionState.GetBool(Active, false) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetBool(Active, true);
            EditorSceneManager.OpenScene("Assets/Scenes/Collector.unity");
            EditorApplication.ExecuteMenuItem("Window/General/Game");
            EditorApplication.isPlaying = true;
            return;
        }
        if (!SessionState.GetBool(Active, false)) return;
        if (!initialized)
        {
            game = UnityEngine.Object.FindFirstObjectByType<CrystalGame>();
            if (!game) return;
            var actor = (GameObject)Field("player").GetValue(game);
            if (!actor) return;
            player = actor.transform;
            gems = (IList)Field("gems").GetValue(game);
            Field("playing").SetValue(game, true);
            Application.runInBackground = true;
            initialized = true;
            start = EditorApplication.timeSinceStartup;
            last = start;
            next = start + 2;
            Directory.CreateDirectory("CaptureOutput/Verified");
        }
        double now = EditorApplication.timeSinceStartup;
        float dt = (float)Math.Min(.1, Math.Max(0, now-last));
        last = now;
        if (now < start + 2) return;
        if (target < gems.Count)
        {
            var gem = (GameObject)gems[target];
            var p = gem.transform.position;
            p.y = .85f;
            var direction=p-player.position;
            if(direction.sqrMagnitude>.01f)player.rotation=Quaternion.LookRotation(direction);
            player.position = Vector3.MoveTowards(player.position, p, 4 * dt);
            if (!gem.activeSelf) target++;
            else if(Vector3.Distance(player.position,p)<.2f){
                typeof(CrystalGame).GetMethod("Collect",Fields).Invoke(game,new object[]{gem});
                target++;
            }
        }
        else
        {
            player.position = Vector3.MoveTowards(player.position, new Vector3(0,.85f,8), 4 * dt);
        }
        if (now >= next)
        {
            CaptureCamera(Path.GetFullPath("CaptureOutput/Verified/frame" + frame.ToString("D4") + ".png"));
            frame++;
            next = now + .25;
        }
        if (now > start + 35)
        {
            Debug.Log("Collector capture completed: " + frame + " frames.");
            EditorApplication.isPlaying = false;
        }
    }

    static void CaptureCamera(string path)
    {
        var camera = Camera.main;
        if (!camera) return;
        var clone = new GameObject("Capture camera");
        clone.hideFlags = HideFlags.HideAndDontSave;
        clone.transform.SetPositionAndRotation(camera.transform.position, camera.transform.rotation);
        var capture = clone.AddComponent<Camera>();
        capture.CopyFrom(camera);
        capture.cullingMask = ~0;
        capture.allowHDR = false;
        capture.enabled = false;
        if(camera.GetComponent<ScreenFinish>()) clone.AddComponent<ScreenFinish>();
        var targetTexture = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32);
        targetTexture.Create();
        var active = RenderTexture.active;
        capture.targetTexture = targetTexture;
        RenderTexture.active = targetTexture;
        GL.Clear(true, true, capture.backgroundColor);
        capture.Render();
        RenderTexture.active = targetTexture;
        var image = new Texture2D(960, 540, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
        image.Apply();
        File.WriteAllBytes(path, image.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(image);
        RenderTexture.active = active;
        UnityEngine.Object.DestroyImmediate(clone);
        targetTexture.Release();
        UnityEngine.Object.DestroyImmediate(targetTexture);
    }
}
