# Crystal Collector

Computer Graphics · Winter 2026/27

Collect five crystals in a small arena and reach the golden gate. The scene is generated at runtime. The project uses Unity 6000.0.47f1 and the Built-in Render Pipeline.

## Run
Open this folder in Unity Hub with Unity 6000.0.47f1. Open Assets/Scenes/Collector.unity and press Play. Press Start or Enter.

## Controls
WASD or arrow keys move. Click a nearby crystal to select it. C switches perspective and orthographic views. Enter restarts after winning.

## Implementation
| Topic | Location | Status |
|---|---|---|
| Transform hierarchy | OrbitGuide.Initialize | Parent, child and orb |
| Scripted transforms and quaternions | CrystalGame.Update | Movement, rotation and scale |
| Projection | CrystalGame.Update | C toggles camera |
| Model-view-projection | Resources shaders | UnityObjectToClipPos transforms object vertices through the model, view and projection matrices |
| Procedural mesh | CrystalGame.BuildFloor, CrystalMesh | Generated vertices and triangles; floor has UVs |
| Bézier | OrbitGuide.Update | De Casteljau interpolation |
| Procedural texture and tiling | CrystalGame.BuildFloor | Generated tile texture and repeated UVs |
| Custom lighting | CollectorLighting.shader | Lambert diffuse and Blinn-Phong specular |
| Fresnel | CrystalRim.shader | View-dependent rim |
| Lighting | CrystalGame.Start | Directional, point and spot |
| Raycast | CrystalGame.Update | Camera selection |
| Physics | CrystalGame.Start | Kinematic rigidbody and colliders |
| Particles and audio | CrystalGame.Collect | Collection sparks and generated chime |
| Menu | CrystalGame.OnGUI | Start and restart |

## Requirements still to complete
The Unity editor could not be launched because its licensing client did not connect. C# compilation was checked separately against Unity assemblies. Runtime behavior and shader compilation remain unverified. AnimationSetup generates clips and a blend tree on editor import. The original Blender model is in Source/Pedestal.blend, with its FBX and albedo texture under Assets/Resources. Source/create_pedestal.py reproduces these files. The input adapter supports the Input System when enabled and otherwise uses legacy input. Build commands set linear color space.

Verify the course requirements in Unity. In particular, confirm the character rig and blend tree, enable the Input System, and add baked lighting or light probes. Confirm post-processing and WebGL performance in a real build.

## Submission
The presentation is in Docs/CrystalCollector.pptx. Add team names and student IDs, contribution details, real screenshots and GIF, demo video and live links. Build WebGL and desktop versions, test the public link and add release v1.0. Use real commits from each contributor. The course requires 20 meaningful commits over several weeks. Do not fabricate history.

## Credits and AI disclosure
The scripts, shaders, generated geometry, texture and chime were drafted with ChatGPT assistance. Review and understand them before presenting. Add licenses and links for any external assets used later.

## Build tools
After opening the project, use Crystal Collector > Build Windows or Build WebGL. WebGL requires the WebGL Build Support module for this editor version. Builds are written under Builds/. Test the scene and builds in Unity before submission.
