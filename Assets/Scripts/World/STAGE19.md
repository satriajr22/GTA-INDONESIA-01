# Stage 19 — Dynamic weather forecast

`WeatherForecastController` schedules weather changes through the existing `WeatherSystem`, with configurable weighted weather choices, a deterministic random seed, and a live Indonesian forecast/countdown overlay.

## Setup

1. Add `WeatherForecastController` to an active scene object and assign the scene's `WeatherSystem` (it attempts to find one automatically).
2. Set minimum/maximum weather durations and optionally configure weighted weather choices in the Inspector. The current weather is excluded from the next forecast when there are alternative positive-weight entries.
3. Assign rain particles, audio, sun, and fog settings on `WeatherSystem` as needed. The forecast controller selects weather; the existing system applies the configured effects.
4. Disable **Show Forecast** to suppress the built-in overlay while retaining scheduled changes. Use `SetWeatherNow` from gameplay scripts to force a weather change.

This is a local prototype scheduler, not a meteorological simulation. Check that the weather prefab references and particle/audio effects are configured and test transitions in Unity.
