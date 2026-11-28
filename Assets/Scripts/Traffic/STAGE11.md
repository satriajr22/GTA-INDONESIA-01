# Stage 11 — Routed ambient traffic

Stage 11 adds a route-based traffic prototype. Place `TrafficRoute` on an empty scene object and assign waypoint Transforms in the order vehicles should travel. For a closed loop, enable **Loop**. Add `TrafficDirector` to a scene object and assign one or more routes; it spawns a bounded number of lightweight cars at route waypoints. `TrafficRouteAgent` handles steering, acceleration, waypoint progression, and braking for obstacles.

This system does not automatically create roads or route markers and is not connected to the older `VehicleTrafficAgent` used by the Stage 3 population factory. Avoid attaching both traffic controllers to the same vehicle. Test route geometry, collision behavior, and density in Unity; the repository has not been compiled or run here.
