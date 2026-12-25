# Crystal Collector

A small Unity 6 computer graphics game. Collect five crystals and reach the gate.

## Play

Extract the Windows v1.0 ZIP and run CrystalCollector.exe. Keep the executable next to its Data folder.

For the source project, open this folder in Unity Hub using **6000.0.47f1**. Open **Assets/Scenes/Collector.unity** and press Play.

| Control | Action |
| --- | --- |
| Enter / Start | Begin or restart |
| WASD / arrow keys | Move |
| Mouse click | Select a nearby crystal |
| C | Switch perspective and orthographic views |

## Graphics techniques

| Topic | Implementation |
| --- | --- |
| Transform hierarchy and Bézier | OrbitGuide uses parent and child transforms and De Casteljau interpolation |
| Quaternions | CrystalGame rotates the explorer with Quaternion.Slerp |
| Projection and MVP | Camera projection toggle and UnityObjectToClipPos in the shaders |
| Mesh and UVs | Generated floor and crystal meshes, tiled floor UVs |
| Blender and PBR | UV-unwrapped pedestal and skinned explorer in Source, with albedo, normal and metallic maps |
| Shading | Collector/BlinnPhong uses diffuse and specular terms, Collector/CrystalRim uses a view-dependent rim |
| Rendering | Directional, point and spot lights, a reflection probe, tone mapping and vignette |
| Picking and physics | Camera raycast, colliders, kinematic player and falling rigidbodies |
| Animation | Imported skinned idle and walk clips, blend tree and eased gate animation |
| Effects and input | Collection particles, generated chime, start menu and Input System adapter |

## Presentation materials

- [Nine-slide presentation](Docs/CrystalCollector.pptx)
- [Narrated demonstration](Docs/CrystalCollector-Demo.mp4)
- [Gameplay GIF](Docs/CrystalCollector-Gameplay.gif)
- [Screenshots](Docs/Screenshots/)
- [Turkish speaking notes](Docs/Sunum-Notlari.md)

## Build

Use **Crystal Collector > Build Windows** or **Build WebGL** in the Unity menu. Builds are written under Builds/. WebGL requires the matching WebGL Build Support module in Unity Hub. Both builds were completed in Unity 6000.0.47f1. The WebGL build was played through to the exit in a local browser. Public hosting has not been verified.

## Submission

Add both students' names and IDs to the presentation, and describe their actual contributions. Publish the repository and WebGL build to the course-approved hosting location, test the public link, and create the v1.0 release with the Windows ZIP. The course asks for meaningful commits over several weeks. Record only real work and authorship.

## Credits

The geometry, textures, shaders, scripts and chime were created for this project with ChatGPT assistance. Blender source files and generation scripts are in Source/. Review the implementation and be ready to explain it during the presentation.
