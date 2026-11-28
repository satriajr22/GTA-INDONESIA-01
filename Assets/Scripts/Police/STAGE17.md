# Stage 17 — Police dispatch and pursuit response

`PoliceDispatchSystem` connects the wanted level to a bounded patrol response. It dispatches one configured officer prefab at a time until the officer count reaches the wanted level (up to the configured cap). The existing `PolicePursuitAgent` handles detection, pursuit, and arrest; officers are removed as wanted level falls or clears.

## Unity setup

1. Add `PoliceDispatchSystem` to an active scene object.
2. Assign an officer prefab containing `PolicePursuitAgent` and its required `NPC.PedestrianAgent`.
3. Assign one or more patrol spawn-point Transforms. Place them in suitable world locations and orient them toward their patrol routes; avoid putting them inside geometry.
4. Configure the officer cap and dispatch interval. Set `despawnWhenWantedClears` to control cleanup after wanted level reaches zero.
5. Trigger crimes using `CrimeTrigger` or `WantedSystem.ReportCrime`, then verify dispatch, pursuit, arrest, and cleanup in Play mode.

This prototype uses explicit scene spawn points and does not provide pathfinding, dispatch radio, or police vehicle AI. Validate prefab composition and spawn placement in Unity.
