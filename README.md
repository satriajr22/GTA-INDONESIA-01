# GTA INDONESIA: REAL LIFE OPEN WORLD — Stage 1 prototype

This repository now contains the source for a **playable Stage 1 blockout**, not a finished AAA game. The runtime bootstrap creates a small connected Jakarta-inspired test district, a controllable character proxy, third-person camera, and landscape touch controls. It uses no third-party packages.

## Open and run

1. Install Unity 6 (6000.x) with Android Build Support, Android SDK/NDK tools, and OpenJDK.
2. Create a new **Universal 3D (URP)** project, then copy this repository's `Assets/` folder into it. (This source repository is not yet a complete Unity project with generated URP assets or scenes.)
3. In **Edit > Project Settings > Player > Other Settings**, set Active Input Handling to **Input Manager (Old)** or **Both**. Restart the editor if prompted. Landscape is selected under Resolution and Presentation.
4. Create an empty scene object named `GameBootstrap`, attach `Assets/Scripts/Environment/GameBootstrap.cs`, and press Play. The scene and district are generated at runtime.
5. In Editor use WASD, mouse to look, left Shift to sprint, and Space to jump. On Android use landscape; drag the left lower half to move, drag the right half to look, and use the on-screen Sprint/Jump controls.
6. For Android, select Android in Build Profiles, choose ARM64, and build. Vulkan/OpenGLES settings should be selected/tested per device in Player Settings; this repository does not include tested device-specific graphics configuration.

## Included and working

- Runtime-generated road/sidewalk/building blockout with a cross street and daylight/fog.
- CharacterController movement, camera-relative walking, sprint, jump, third-person orbit/follow camera, and basic collision.
- Touch joystick, right-side camera drag, sprint and jump HUD; keyboard/mouse support in Editor.
- Offline runtime; no network dependency.

## Not implemented yet (do not treat as complete)

- Production human/vehicle/building meshes, PBR textures, rigs, animation, audio, detailed Jakarta landmarks, and art direction.
- URP project assets, a saved scene, Input System package/action maps, Cinemachine, Addressables, LOD/occlusion/world streaming, missions, combat, NPC/traffic/police, saving, and APK test results.
- Stage 1 visual content is deliberately a blockout. Replace the marked capsule and primitive buildings with licensed/owned assets before presenting as a finished game.

## Code layout

- `Assets/Scripts/Environment/GameBootstrap.cs` — temporary runtime test district and startup.
- `Assets/Scripts/Player/PlayerController.cs` — basic character movement.
- `Assets/Scripts/Camera/ThirdPersonCamera.cs` — third-person camera orbit/follow.
- `Assets/Scripts/UI/MobileControls.cs` — prototype mobile touch controls.

This is source code only. It has not been compiled or run in Unity in this environment, so validate the Unity console and test touch behavior on target Android devices before extending the project.
