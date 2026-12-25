# Crystal Collector

**Computer Graphics | Winter Semester 2026/27 | Unity Course Project**

**Team:** AHMED CAKO and BERKAN BEKJIRI

**Repository:** https://github.com/ahmedcako/cg-unity-cako-bekjiri

**Live WebGL:** https://ahmedcako.github.io/cg-unity-cako-bekjiri/

**Demo:** [Narrated video](https://github.com/ahmedcako/cg-unity-cako-bekjiri/releases/download/v1.1/CrystalCollector-Demo.mp4)  
**Course files:** [v1.1 release](https://github.com/ahmedcako/cg-unity-cako-bekjiri/releases/tag/v1.1)

## Description

Crystal Collector is a short 3D exploration game set in a crystal arena. The player moves through the arena and collects five crystals. Each collection triggers a particle effect and a sound. After the final crystal, the gate opens. The player can switch between perspective and orthographic cameras. Reaching the gate completes the game and allows a restart.

## Screenshots

![Arena](Docs/Screenshots/01-arena.png)
![Collection](Docs/Screenshots/02-collect.png)
![Sparks](Docs/Screenshots/03-sparks.png)
![Gate](Docs/Screenshots/04-gate.png)

![Gameplay](Docs/CrystalCollector-Gameplay.gif)

## Controls

| Input | Action |
| --- | --- |
| Enter or Start | Begin |
| WASD or arrow keys | Move |
| Left mouse button | Select a nearby crystal |
| C | Switch camera projection |
| Enter or Restart after winning | Restart |

## Topic mapping

The scene is `Assets/Scenes/Collector.unity`. Most arena objects are created at runtime by `Assets/Scripts/CrystalGame.cs`. Shader files are in `Assets/Resources/`.

| Requirement | Location | Implementation |
| --- | --- | --- |
| M: Transform hierarchy | OrbitGuide.cs, Guide parent / Guide path / Guide orb | Three levels demonstrate local and world transforms. |
| M: Scripted transforms | CrystalGame.cs, Crystal objects | Update moves, rotates and scales crystals with elapsed time based on Time.deltaTime. |
| M: Quaternion rotation | CrystalGame.cs, Explorer | Quaternion.Slerp interpolates toward LookRotation. Quaternion interpolation avoids Euler-angle gimbal lock. |
| M: Projection | CrystalGame.cs, Main Camera | C toggles orthographic and perspective projections. |
| M: MVP | CollectorLighting.shader | UnityObjectToClipPos transforms local vertices through model, view and projection into clip space. |
| B: Vertex displacement | Not implemented | The flow shader animates UVs only. |
| B: Manual camera | CrystalGame.cs, PositionCamera | Fixed camera orientation uses Quaternion.LookRotation. |
| M: Blender model | Source/Pedestal.blend, Assets/Resources/Models/Pedestal.fbx | Original procedural Blender pedestal with UVs and exported mesh. |
| M: Procedural mesh | CrystalGame.cs, BuildFloor | Mesh vertices, triangles, UVs and recalculated normals form the floor. |
| M: Curve | OrbitGuide.cs | De Casteljau interpolation evaluates a cubic Bezier path. |
| B: CSG / sculpting | Not implemented | No CSG or sculpting demonstration. |
| B: Voxels / LOD | Not implemented | No voxel terrain or LOD setup. |
| M: UV unwrapping | Source/Pedestal.blend, Pedestal.fbx | The pedestal uses a UV map for its albedo texture. |
| M: PBR maps | CrystalGame.cs, MakeNormal / MakeMetal, PedestalAlbedo.png | Gold material uses albedo, normal and metallic maps. |
| M: Tiling and animated UV | BuildFloor, Flow.shader | Floor UVs repeat the tile. Flow.shader scrolls UVs with time. |
| M: Procedural texture | BuildFloor | Code generates a repeating tile texture. |
| M: Skybox and filtering | CrystalGame.cs, Start / BuildFloor | Procedural skybox. The generated floor texture uses trilinear filtering and mipmaps. |
| B: Render texture / decals | Not implemented | No minimap or decal blending. |
| M: Custom shaders | CollectorLighting.shader, CrystalRim.shader | Custom lighting and view-dependent rim shaders. |
| M: Lighting model | CollectorLighting.shader | Lambert uses saturate(dot(n,l)). Blinn-Phong uses the half vector and a gloss exponent. |
| M: Normal mapping | CrystalGame.cs, gold material | The Standard material reads the generated normal map. |
| M: Emission / transparency | CrystalGame.cs, cyan material | The cyan material is configured for emission. The rim shader adds a view-dependent highlight. |
| B: Parallax / shading comparison | Not implemented | No parallax or shading-mode comparison. |
| M: Lights and shadows | CrystalGame.cs, Sun / Crystal glow / Gate spotlight | Directional, point and spot lights illuminate the arena. The sun casts soft shadows. |
| M: Reflection / probes | CourseSceneSetup.cs, Collector.unity, Scenes/Collector/LightingData.asset | A baked reflection map and 50 baked Light Probes accompany the realtime arena ReflectionProbe. |
| M: Linear and post-processing | ProjectSettings, CourseSceneSetup.cs, CollectorPostProfile.asset | Linear color space and MSAA are enabled. A global Unity post-processing volume provides neutral tonemapping and vignette. |
| M: Raycast | CrystalGame.cs, Update | Physics.Raycast picks nearby crystals from the camera. |
| M: Performance | CrystalGame.cs, WebGL build | Unity renderer frustum culling is used. A complete 30 FPS benchmark has not been recorded. |
| B: SSAO / debug menu | Not implemented | The global post-processing volume provides tonemapping and vignette. |
| M: Keyframes and easing | Assets/Resources/Animation/GateOpen.anim, AnimationSetup.cs | Gate motion uses an eased animation curve. |
| M: Skeleton and blend tree | Explorer.fbx, SkinnedExplorer.controller, CrystalGame.cs | Skinned explorer uses idle/walk animation with a speed blend. |
| M: Physics | PhysicsMote.cs, CrystalGame.cs | Rigidbodies, colliders, gravity, forces and collision callbacks. |
| M: Particles | CrystalGame.cs, Collect | Crystal collection emits sparks. |
| B: IK / cloth / crowd | Not implemented | No IK, cloth or crowd simulation. |
| M: Input | CollectorInput.cs | Unity Input System keyboard and mouse adapter. |
| M: Menu and restart | CrystalGame.cs, OnGUI | Start screen, controls and restart after victory. |
| M: Audio | CrystalGame.cs, Start / Collect | A generated sine-wave chime plays on collection. |

## Verification

See [Verification](Docs/Verification.md) for completed checks and remaining course requirements.

## How to run

Use Unity 6000.0.47f1 with the Built-in Render Pipeline. Open the project in Unity Hub, open `Assets/Scenes/Collector.unity`, and press Play. The project menu contains **Crystal Collector > Build Windows** and **Build WebGL**. Install the matching WebGL Build Support module to build for browsers.

## Team contribution

AHMED CAKO and BERKAN BEKJIRI are the submitting team. Individual contributions and student IDs must be supplied by the students based on their actual work. The existing Git history does not establish separate student authorship or contributions spread across multiple weeks. Changes uploaded through the account were prepared with ChatGPT assistance. Students should document their actual contributions.

## Credits and licenses

Project geometry, textures, scripts and the collection chime were generated for this project with ChatGPT assistance. Blender source files and generation scripts are in `Source/`. Unity packages, including Post Processing 3.4.0, and built-in shaders are subject to their respective Unity licenses. No third-party model or audio pack was used.

## AI-tool disclosure

ChatGPT assisted with planning, C# and HLSL code, procedural Blender assets, documentation, presentation materials and testing. The students should review the code and be ready to explain the implementation.




