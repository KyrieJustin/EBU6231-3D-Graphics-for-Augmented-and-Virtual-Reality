# EBU6231: 3D Graphics for Augmented and Virtual Reality

Coursework submission by **Yitao Luo** for EBU6231 at Queen Mary University of London.

This repository contains two connected graphics projects: an interactive OpenGL voxel scene and a Unity VR experience that reconstructs the same model through a custom C++-to-Unity data pipeline.

## Demo Videos

- [Level 1: OpenGL Demo](https://www.bilibili.com/video/BV1wRSMBpESR)
- [Level 2: Unity VR Demo](https://www.bilibili.com/video/BV1HRSMBHEov)

## Level 1: OpenGL Voxel Scene

The Level 1 project builds a bespoke voxel character and environment in C++ with OpenGL. Its main technical features include:

- Mixed-resolution voxel modelling for the body, face, accessories, and neon text
- Procedural breathing, eyebrow, scanner-glint, water, and particle animations
- Dynamic lighting, gradient colouring, fog, and atmospheric depth
- Cinematic camera mode and a six-degree-of-freedom free camera
- C++ export of voxel positions and colours for reconstruction in Unity

![Level 1 voxel scene](level1/screenshot1.png)

### Controls

| Input | Action |
| --- | --- |
| `C` | Toggle cinematic/free-roam camera |
| `W` / `A` / `S` / `D` | Move the camera |
| `Q` / `E` | Rotate the camera |
| `R` / `F` | Move up/down |

### Running Level 1

1. Open the Visual Studio project under `OpenGL_Project/`.
2. Ensure the required OpenGL dependencies are available to the project.
3. Build and run the project in Visual Studio.

The standalone source snapshot used for the submission is also available under `level1/`.

## Level 2: Unity VR Experience

Level 2 imports the OpenGL model into a stylized low-poly Unity environment. A custom C# importer parses the data exported by the C++ project and rebuilds the voxel meshes and colours inside Unity.

Key features include:

- Custom C++ serialization and C# voxel reconstruction pipeline
- Universal Render Pipeline lighting and real-time shadows
- First-person/VR exploration controls
- Integration of the reconstructed character into a complete 3D environment

### Running Level 2

1. Install **Unity 2022.3.62f2c1** (or a compatible Unity 2022.3 LTS editor).
2. In Unity Hub, add `Unity_Project_Level2_Yitao_Luo_221171268/` as an existing project.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Enter Play Mode to explore the scene.

## Repository Structure

| Path | Contents |
| --- | --- |
| `level1/` | Level 1 C++ source and screenshots |
| `OpenGL_Project/` | Visual Studio OpenGL project |
| `Unity_Project_Level2_Yitao_Luo_221171268/` | Clean Unity Level 2 project |
| `level2/My project/` | Unity development project snapshot |
| `Files for OpenGL Models/` | Supporting OpenGL model files |
| `Stretch_Features_221171268.txt` | Detailed technical highlights |
| `Demo_Video_Links_221171268.txt` | Alternative video and download links |

Generated Unity caches, Visual Studio build data, and the local MP4 demo files are excluded from Git. Use the streaming links above to view the demonstrations.
