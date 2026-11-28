# Stage 10 — Save slots and persistent progression

- Three local save slots store player position and health, cash, wanted level/heat, active mission, completed mission IDs, and a UTC save timestamp.
- `SaveLoadMenu` provides a prototype save/load panel. Add it to an active scene object.
- The versioned save model rejects unsupported or malformed payloads instead of applying partial state.

## Setup

Add `SaveGameManager`, `SaveLoadMenu`, and the gameplay systems to the active scene. Use the menu buttons to save or load a slot. Ensure the player has `HealthComponent` and mission/economy/wanted managers exist for those values to be captured. Unity `PlayerPrefs` is local device storage and is not encrypted or cloud-synchronized; do not use it for secrets or authoritative multiplayer data.
