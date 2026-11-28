# Stage 9 — Mission and checkpoint gameplay

- `MissionSystem` supports configurable objective positions/radii, mission start/completion events, rewards, save calls, and optional automatic progression.
- `MissionHUD` displays the active mission, description, distance to checkpoint, and a short completion banner.
- `MissionObjectiveTrigger` can move the active mission's objective when the player enters a trigger (useful for branching or multi-step missions).

## Unity setup

Add `MissionSystem` and `MissionHUD` to scene objects. Configure missions in the Inspector, or leave the list empty to use the built-in prototype objectives. Optionally assign a checkpoint marker Transform. For dynamic objectives, create a trigger collider with `Is Trigger` enabled and attach `MissionObjectiveTrigger`. Ensure the scene has `EconomySystem` for money rewards and a `SaveGameManager` for player-position saving.

This is prototype code; configure and validate the mission sequence and UI in the Unity Editor before a gameplay build.
