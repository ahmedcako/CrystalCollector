# Crystal Collector — English speaking notes

Suggested timing is ten minutes including the demonstration. Practice the handover together. Assign sections according to the work each student actually understands.

## Slide 1 — Introduction | Ahmed | 40 seconds

Hello everyone. We are Ahmed Cako and Berkan Bekjiri. Our project is Crystal Collector, a small 3D exploration game built in Unity. We designed a compact arena so that the player can see the computer graphics techniques during normal play. We will introduce the goal, explain the graphics and animation, and finish with a short demonstration.

## Slide 2 — Game goal | Ahmed | 45 seconds

The player explores the arena and collects five crystals. Every collection produces a visual burst and a sound. When the last crystal is collected, the gate opens. The player can then reach the exit and restart. The controls are deliberately simple. Use WASD or the arrow keys to move, click a nearby crystal to select it, and press C to switch the camera projection.

## Slide 3 — Transformations | Ahmed | 75 seconds

The guide orb is organized as a transform hierarchy. A parent defines the coordinate system for its children. The path object and the orb inherit those transforms. This makes it possible to move the whole guide by changing the parent. The explorer turns toward the direction of movement using Quaternion.Slerp. Interpolation makes the turn smooth. The camera can use perspective projection, where distant objects appear smaller, or orthographic projection, where their apparent size is independent of distance. We can show that difference during the demo.

## Slide 4 — Modeling | Ahmed | 75 seconds

The floor is a procedural mesh. The script creates vertices and triangles, assigns UV coordinates, and calculates normals. The triangles define the visible surface. The normals help the lighting calculation determine how the surface faces the light. The guide follows a cubic Bezier curve evaluated with De Casteljau interpolation. We also created a pedestal in Blender, unwrapped its UVs and exported it to FBX. The source Blender file and generation script are in the project.

## Slide 5 — Texture mapping | Berkan | 70 seconds

UV coordinates connect points on a mesh to positions in a texture. The floor repeats a generated tile across the arena. The flow shader offsets the UV coordinates over time to give the surface a subtle moving detail. The pedestal uses albedo, normal and metallic maps. The normal map changes the lighting response at a finer scale than the mesh geometry. The metallic map controls how metallic the material appears under the Standard shader.

## Slide 6 — Shading | Berkan | 75 seconds

The custom lighting shader combines diffuse and specular terms. For Lambert diffuse, we calculate the dot product of the surface normal and the light direction and clamp negative values. A surface facing the light receives more diffuse illumination. Blinn-Phong specular uses a half vector between the light and view directions to produce a highlight. The crystal rim shader uses the viewing angle to brighten edges. This is a useful stylized approximation of a Fresnel-like effect.

## Slide 7 — Rendering | Berkan | 70 seconds

The arena uses directional, point and spot lights. The directional light casts shadows, and the smaller lights emphasize the crystals and the gate. A reflection probe captures the surroundings. The scene also includes baked lighting data and a grid of light probes. The camera uses a global post-processing volume with neutral tone mapping and a vignette. Linear color space is enabled in the project settings. The README maps these techniques to the relevant scene objects and scripts.

## Slide 8 — Animation and simulation | Berkan | 70 seconds

The explorer has a skinned model with idle and walk clips. An animation controller blends between them according to movement speed. The gate uses an eased animation curve so its motion starts and ends smoothly. Physics motes use rigidbodies, colliders and gravity. Collision callbacks respond when objects touch. Collecting a crystal creates particles and plays the collection chime. These small effects provide feedback about the player's progress.

## Slide 9 — Demonstration and close | Both | 100 seconds

Start the browser game. Move toward a crystal and collect it. Point out the particles and the change in the counter. Press C and compare the two projections. If time permits, collect the remaining crystals and show the gate opening. Explain one lighting calculation using the normal and light direction. Close by showing the repository README, which links to the source, Windows build and video. Thank the audience and invite questions.

## Possible questions

Why use quaternions? They support smooth interpolation of rotations and avoid the gimbal-lock issue associated with Euler-angle representations.

What is a UV coordinate? It identifies a position on a texture so that the texture can be sampled on a mesh surface.

What is the difference between diffuse and specular lighting? Diffuse light depends on the surface orientation relative to the light. Specular highlights also depend on the view direction.

How does the gate open? Collecting the final crystal triggers the gate animation. Its eased keyframes control the opening motion.

The course allows five minutes for questions after the presentation.
