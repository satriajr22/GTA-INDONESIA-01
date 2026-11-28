# Stage 20 — Mobile world interactions

Stage 20 adds a dedicated **INTERACT** touch control and connects it to nearby service points, including hospitals, mechanics, gas stations, and convenience stores. Desktop interaction remains on **F**. The prompt indicates the appropriate input for the current platform.

## Setup and testing

- Ensure `MobileControls` and `WorldInteraction` are active on the player, and configure service points as described in the world interaction setup.
- On mobile, approach a service until its prompt appears and tap **INTERACT**. On desktop, press **F**.
- Check the result message, distance, money, and vehicle requirements for each service. Avoid placing the interact button over other touch controls on unusual screen aspect ratios; adjust its rectangle in `MobileControls` if needed.

The prototype uses immediate-mode GUI controls. Validate touch placement and interaction behavior on the target device and screen orientation.
