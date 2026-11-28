# Stage 15 — Settings and accessibility

Stage 15 adds a local settings manager and an in-game panel for master volume, camera sensitivity, graphics quality, and target frame rate.

## Setup

1. Add `GameSettingsManager` and `SettingsMenu` to active scene objects.
2. Press **Escape** to open or close the settings panel. Use the sliders and buttons, then select **Simpan** to persist settings on the device.
3. Quality buttons use the quality levels configured in Unity Project Settings. Target frame-rate requests are platform-dependent and should be tested on-device.

Settings use local `PlayerPrefs`; they are not cloud-synchronized. This prototype does not yet include full key rebinding, localization, or platform-native accessibility controls.
