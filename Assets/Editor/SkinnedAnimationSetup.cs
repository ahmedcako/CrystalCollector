using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class ExplorerImporter : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (assetPath != "Assets/Resources/Models/Explorer.fbx") return;
        var importer = (ModelImporter)assetImporter;
        importer.animationType = ModelImporterAnimationType.Generic;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
    }

    void OnPreprocessAnimation()
    {
        if (assetPath != "Assets/Resources/Models/Explorer.fbx") return;
        var importer = (ModelImporter)assetImporter;
        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips) clip.loopTime = true;
        importer.clipAnimations = clips;
    }
}

[InitializeOnLoad]
public static class SkinnedAnimationSetup
{
    static SkinnedAnimationSetup() { EditorApplication.delayCall += Ensure; }

    static void Ensure()
    {
        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
        const string model = "Assets/Resources/Models/Explorer.fbx";
        const string output = "Assets/Resources/Models/SkinnedExplorer.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(output)) return;
        var clips = AssetDatabase.LoadAllAssetsAtPath(model).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview__")).ToArray();
        var idle = clips.FirstOrDefault(c => c.name.IndexOf("Idle", StringComparison.OrdinalIgnoreCase) >= 0);
        var walk = clips.FirstOrDefault(c => c.name.IndexOf("Walk", StringComparison.OrdinalIgnoreCase) >= 0);
        if (!idle || !walk) { Debug.LogWarning("Explorer idle/walk clips were not imported."); return; }
        var controller = AnimatorController.CreateAnimatorControllerAtPath(output);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        var tree = new BlendTree { name = "Idle Walk", blendType = BlendTreeType.Simple1D,
            blendParameter = "Speed", useAutomaticThresholds = false };
        AssetDatabase.AddObjectToAsset(tree, controller);
        tree.AddChild(idle, 0);
        tree.AddChild(walk, 1);
        var state = controller.layers[0].stateMachine.AddState("Movement");
        state.motion = tree;
        controller.layers[0].stateMachine.defaultState = state;
        AssetDatabase.SaveAssets();
    }
}
