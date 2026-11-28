# Stage 14 — Runtime performance controls

Stage 14 adds optional distance-based simulation throttling, a frame-time adaptive quality controller, and an FPS/quality overlay.

## Setup

- Attach `DistanceSimulation` to nonessential NPC or ambient props. Assign only behaviours safe to pause when far away (for example, their AI); do not disable colliders or gameplay systems needed at a distance. If no list is assigned, it selects other behaviours on the same object.
- Attach `AdaptiveQualityManager` to a persistent scene object to set the target frame rate and optionally adjust one Unity quality level at a time based on average FPS. Configure quality levels in Project Settings > Quality. Disable this component if the project should use a fixed quality profile.
- Add `PerformanceHUD` during development to see a lightweight FPS and current quality label.

Adaptive quality is a heuristic and can cause visible profile changes; test on representative devices and tune thresholds. These helpers do not replace Unity Profiler, memory profiling, or device-specific build testing.
