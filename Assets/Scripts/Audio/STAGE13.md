# Stage 13 — Audio feedback layer

Stage 13 adds configurable audio feedback scripts without bundling third-party or unlicensed audio assets.

## Setup

- Add `AudioFeedbackManager` to one active scene object for centralized 2D UI sounds and one-shot positional audio. Call `PlayUi(clip)` or `PlayAt(clip, position)` from gameplay code.
- Add `FootstepAudio` beside the player's `CharacterController`, then assign one or more appropriately licensed footstep clips.
- Add `CollisionAudioFeedback` to a Rigidbody vehicle or other collider and assign impact clips. Adjust the impact threshold and cooldown to suit the asset and gameplay scale.
- `AmbientAudioController` remains available for day/night ambience.

This is a configurable audio layer only; no sound assets are included. Import licensed audio, configure mixer/routing and mobile compression in Unity, and verify levels, clipping, and performance on target devices.
