# Stage 18 — Autosave lifecycle

Stage 18 adds `AutoSaveController`, which periodically saves to a selected `SaveSlotService` slot and can also save when the app is paused, loses focus, or quits. It uses a minimum spacing guard to avoid repeated writes during rapid lifecycle callbacks.

## Setup

1. Add `AutoSaveController` to a scene object. Keep its default slot reserved for autosaves, since periodic saves overwrite that slot.
2. Choose the interval and lifecycle callbacks in the Inspector. Enable persistence across scenes if the controller should remain active while loading other scenes.
3. Ensure a `PlayerController` is present when saving; `SaveSlotService.Save` returns `false` if none exists. The other gameplay systems are captured when present.
4. Test suspend/resume and force-close behavior on target mobile devices. Operating systems may terminate an app without delivering a final quit callback, so the periodic save remains important.

Save data uses local `PlayerPrefs`; it is not encrypted or cloud-backed.
