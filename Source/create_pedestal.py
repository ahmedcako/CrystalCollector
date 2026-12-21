"""Run in Blender 4.x to generate the original pedestal and UVs."""
import bpy
import math
from pathlib import Path
root = Path(__file__).resolve().parents[1] if "__file__" in globals() else Path.cwd()
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=1, depth=.28)
obj=bpy.context.object
obj.name="Collector Pedestal"
bevel=obj.modifiers.new("Edge bevel","BEVEL")
bevel.width=.07
bevel.segments=2
bpy.ops.object.modifier_apply(modifier=bevel.name)
bpy.ops.object.mode_set(mode="EDIT")
bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.uv.smart_project(island_margin=.025)
bpy.ops.object.mode_set(mode="OBJECT")
mat=bpy.data.materials.new("Brass")
mat.diffuse_color=(.8,.43,.12,1)
mat.use_nodes=True
bsdf=mat.node_tree.nodes.get("Principled BSDF")
bsdf.inputs["Base Color"].default_value=(.8,.43,.12,1)
bsdf.inputs["Metallic"].default_value=.7
obj.data.materials.append(mat)
texture_dir=root/"Assets/Resources/Textures"
texture_dir.mkdir(parents=True,exist_ok=True)
image=bpy.data.images.new("Brass Albedo",width=64,height=64)
pixels=[]
for y in range(64):
    for x in range(64):
        grain=.94+.06*math.sin(x*math.pi/4)*math.cos(y*math.pi/8)
        pixels.extend((.8*grain,.43*grain,.12*grain,1))
image.pixels.foreach_set(pixels)
image.filepath_raw=str(texture_dir/"PedestalAlbedo.png")
image.file_format="PNG"
image.save()
image.pack()
node=mat.node_tree.nodes.new("ShaderNodeTexImage")
node.image=image
mat.node_tree.links.new(node.outputs["Color"],bsdf.inputs["Base Color"])
bpy.context.preferences.filepaths.save_version=0
(root/"Source").mkdir(exist_ok=True)
(root/"Assets/Resources/Models").mkdir(parents=True,exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(root/"Source/Pedestal.blend"))
bpy.ops.export_scene.fbx(filepath=str(root/"Assets/Resources/Models/Pedestal.fbx"),use_selection=True)
