# Stage 16 — Integration and readiness checks

Stage 16 adds a runtime scene-readiness checklist and fixes the Stage 12 radar's police lookup to use the existing `NPC.PolicePatrolAgent` component. The earlier HUD referenced a `PolicePursuitAgent` type that is not present in this repository and could prevent compilation.

## Setup and validation

- Add `Stage16ReadinessCheck` to a scene object. It runs one frame after startup, reports missing core components as errors, and reports optional gameplay systems as warnings. Use the Inspector context menu to run it again after changing the scene.
- Optional systems (economy, wanted, missions, save manager, HUD, settings, and audio) are warnings only; the base player and third-person camera are treated as required.
- Resolve any compiler errors first, then press Play and inspect the Unity Console. This source repository does not include a Unity project/test runner, so compilation and device tests still need to be done in the Unity Editor.
