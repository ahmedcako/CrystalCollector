"""Generate an original skinned explorer with idle and walk animations."""
import bpy
import math
from pathlib import Path

root = Path(__file__).resolve().parents[1]
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.context.preferences.filepaths.save_version = 0
arm = bpy.data.armatures.new("Explorer Skeleton")
rig = bpy.data.objects.new("Explorer Rig", arm)
bpy.context.collection.objects.link(rig)
bpy.context.view_layer.objects.active = rig
rig.select_set(True)
bpy.ops.object.mode_set(mode="EDIT")
bones = [
    ("Torso", (0, 0, .65), (0, 0, 1.35), None),
    ("Head", (0, 0, 1.35), (0, 0, 1.75), "Torso"),
    ("LeftArm", (-.38, 0, 1.3), (-.48, 0, .72), "Torso"),
    ("RightArm", (.38, 0, 1.3), (.48, 0, .72), "Torso"),
    ("LeftLeg", (-.18, 0, .72), (-.18, 0, .08), "Torso"),
    ("RightLeg", (.18, 0, .72), (.18, 0, .08), "Torso"),
]
for name, head, tail, parent in bones:
    bone = arm.edit_bones.new(name)
    bone.head, bone.tail = head, tail
    if parent:
        bone.parent = arm.edit_bones[parent]
bpy.ops.object.mode_set(mode="OBJECT")

def material(name, color, metallic):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*color, 1)
    shader.inputs["Metallic"].default_value = metallic
    return mat

brass = material("Explorer Brass", (.8, .43, .12), .65)
glass = material("Visor", (.04, .8, .72), .35)
parts = []
def part(name, bone, pos, scale, mat):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=12, ring_count=8, location=pos)
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    group = obj.vertex_groups.new(name=bone)
    group.add(list(range(len(obj.data.vertices))), 1, "REPLACE")
    parts.append(obj)

part("Suit", "Torso", (0, 0, 1), (.36, .24, .45), brass)
part("Helmet", "Head", (0, 0, 1.57), (.28, .27, .27), brass)
part("Visor", "Head", (0, -.22, 1.58), (.22, .08, .14), glass)
for side, sign in (("Left", -1), ("Right", 1)):
    part(side+" sleeve", side+"Arm", (sign*.43, 0, 1.04), (.13, .16, .32), brass)
    part(side+" boot", side+"Leg", (sign*.18, -.06, .36), (.15, .20, .35), brass)
bpy.ops.object.select_all(action="DESELECT")
for obj in parts:
    obj.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
body = bpy.context.object
body.name = "Explorer Skin"
body.parent = rig
modifier = body.modifiers.new("Skeleton deformation", "ARMATURE")
modifier.object = rig

bpy.context.view_layer.objects.active = rig
bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
for action_name, amplitude in (("Idle", .045), ("Walk", .65)):
    action = bpy.data.actions.new(action_name)
    rig.animation_data_create()
    rig.animation_data.action = action
    for frame in (1, 7, 13, 19, 25):
        phase = (frame-1)/24*2*math.pi
        for name in ("LeftArm", "RightArm", "LeftLeg", "RightLeg"):
            pose = rig.pose.bones[name]
            sign = 1 if name in ("LeftArm", "RightLeg") else -1
            pose.rotation_mode = "XYZ"
            pose.rotation_euler.x = sign*amplitude*math.cos(phase)
            pose.keyframe_insert(data_path="rotation_euler", frame=frame)
    action.use_fake_user = True
rig.animation_data.action = None
bpy.context.scene.frame_set(1)
bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
body.select_set(True)
bpy.context.view_layer.objects.active = rig
folder = root/"Assets/Resources/Models"
folder.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(root/"Source/Explorer.blend"))
bpy.ops.export_scene.fbx(filepath=str(folder/"Explorer.fbx"), use_selection=True,
    add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False, axis_forward="-Z", axis_up="Y")
