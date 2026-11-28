# Stage 8 — World services

Stage 8 adds reusable service-point scripts for hospital healing, vehicle repair, fuel refills, and convenience-store purchases.

## Setup in Unity

1. Add `WorldInteraction` to the player object. Walk within 3 units of a service point and press **F**.
2. Add `WorldServicePoint` to a location object and choose its service type in the Inspector. Set the display name and prices.
3. For a hospital, add `HealthComponent` to the player. For mechanic and gas-station services, bring a vehicle within 6 units. A gas station creates `VehicleFuel` on the vehicle if it does not already have one.
4. For a convenience store, add `PurchaseItem` to the same object and configure its item ID and price.

These are gameplay scripts and placeholder interactions, not authored Jakarta maps, art assets, commercial audio, or a tested build. Create the location geometry and colliders in a Unity scene and verify the service setup there.
