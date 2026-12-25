# English presentation notes

Suggested speaking order. Adjust the split to match the work each student actually understands.

## AHMED CAKO — Slides 1–4

Hello everyone. Our project is Crystal Collector, a small 3D exploration game made in Unity. The goal is to collect five crystals and reach the gate.

The guide orb has a parent, a child and a grandchild. Its local position is evaluated along a cubic Bezier curve using De Casteljau interpolation. The player rotates with Quaternion.Slerp. Quaternions help avoid gimbal lock during rotation.

We generate the floor mesh in code. We provide vertices, triangles and UV coordinates, then calculate normals. The pedestal was created in Blender and exported to FBX.

## BERKAN BEKJIRI — Slides 5–8

The floor texture repeats using UV coordinates. The flow shader changes UVs over time. The pedestal uses a material with albedo, normal and metallic maps.

Our lighting shader calculates diffuse light using the dot product of the normal and light direction. It calculates specular highlights with the half vector. The crystal shader brightens the edges according to the viewing angle.

The scene uses directional, point and spot lights. A reflection probe captures the surroundings. A screen effect adjusts the image and adds a vignette.

The explorer uses a skinned animation controller. The gate has an eased animation. Physics objects respond to gravity and collisions, and collecting a crystal emits particles and plays a sound.

## Both — Slide 9 and demonstration

Start the game. Move with WASD or the arrow keys. Collect a crystal, press C to switch the camera projection, and explain the collection effect. Show the gate after collecting all five crystals. Invite questions about the shader, mesh and animation.

Allow time for the live demonstration and questions. The course specifies a 10-minute presentation and 5 minutes of Q&A.
