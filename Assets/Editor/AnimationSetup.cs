using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

[InitializeOnLoad]
public static class AnimationSetup
{
    const string Folder="Assets/Resources/Animation";
    static AnimationSetup(){EditorApplication.delayCall+=Ensure;}
    static void Ensure()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(Folder+"/Explorer.controller"))return;
        System.IO.Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        var idle=MakeWalk("Idle",2f);
        var walk=MakeWalk("Walk",35f);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(Folder+"/Explorer.controller");
        controller.AddParameter("Speed",AnimatorControllerParameterType.Float);
        var tree=new BlendTree {name="Idle Walk",blendType=BlendTreeType.Simple1D,blendParameter="Speed",useAutomaticThresholds=false};
        AssetDatabase.AddObjectToAsset(tree,controller);
        tree.AddChild(idle,0);tree.AddChild(walk,1);
        var state=controller.layers[0].stateMachine.AddState("Movement");state.motion=tree;
        controller.layers[0].stateMachine.defaultState=state;
        var door=new AnimationClip {name="GateOpen",legacy=true};
        AnimationUtility.SetEditorCurve(door,EditorCurveBinding.FloatCurve("",typeof(Transform),"m_LocalPosition.y"),AnimationCurve.EaseInOut(0,1.5f,1,-1.6f));
        AssetDatabase.CreateAsset(door,Folder+"/GateOpen.anim");
        AssetDatabase.SaveAssets();
    }
    static AnimationClip MakeWalk(string name,float amplitude)
    {
        var clip=new AnimationClip{name=name,frameRate=30};
        foreach(string arm in new[]{"LeftArm","RightArm"}){
            float sign=arm=="LeftArm"?1:-1;
            var curve=new AnimationCurve(new Keyframe(0,sign*amplitude),new Keyframe(.25f,0),new Keyframe(.5f,-sign*amplitude),new Keyframe(.75f,0),new Keyframe(1,sign*amplitude));
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve(arm,typeof(Transform),"localEulerAnglesRaw.x"),curve);
        }
        var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
        AssetDatabase.CreateAsset(clip,Folder+"/"+name+".anim");return clip;
    }
}
