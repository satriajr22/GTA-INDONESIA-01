# Stage 12 — Gameplay HUD and schematic radar

Add `Stage12HUD` to an active scene object to display a compass, health bar, cash, wanted stars, current mission, and a schematic radar. Radar icons show configured mission objectives, route-based traffic (`TrafficRouteAgent`), police (`PolicePursuitAgent`), and world service points. The player is centered; radar orientation is configurable.

This is a simple `OnGUI` prototype and not a rendered map, GPS route planner, or polished responsive UI. It discovers entities periodically, so very large scenes may need a dedicated registry or pooling approach. Test screen scaling and overlapping HUD panels in the target aspect ratios.
