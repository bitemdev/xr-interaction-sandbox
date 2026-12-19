# xr-interaction-sandbox

A small Unity VR scene that exercises common XR interactions: grabbing, snapping into a socket, teleporting, turning, world-space UI and a performance overlay. There is no game design. It is developed and tested with the XR Device Simulator, without headset hardware.

## Requirements

- Unity `6000.5.8f1`
- Packages (`Packages/manifest.json`):
  - XR Interaction Toolkit `3.5.1`
  - OpenXR Plugin `1.17.0`
  - Input System `1.20.0`
  - Universal Render Pipeline `17.5.0`
  - Unity UI `2.5.0`
  - Template defaults: AI Navigation `2.0.14`, Version Control `2.13.5`, Rider `3.0.38`, Visual Studio `2.0.26`, Multiplayer Center `1.0.1`, Test Framework `1.7.0`, Timeline `1.8.12`, Visual Scripting `1.9.12`

## Running in the XR Device Simulator

Open `Assets/Scenes/XRSandbox.unity` and press Play. The on-screen simulator panel lists the keys. `T` and `Y` take the left and right hand, `G` grips and the left mouse button is the trigger.

## Interactions

- **Grabbables:** a light block, a heavy block (Velocity Tracking with smoothing, so it lags behind the hand) and a key.
- **Grab highlight:** cyan on hover, magenta while selected.
- **Socket:** accepts only the key. Yellow on accepted hover, red on rejected hover, green when the key is seated.
- **Teleport:** arc from the right thumbstick, onto the floor only.
- **Turn:** snap turn by default. For smooth turn, on `XR Origin (XR Rig)`: disable `Snap Turn Provider`, enable `Continuous Turn Provider`, and tick `Smooth Turn Enabled` on the right controller.
- **World-space panel:** light on/off button and intensity slider.
- **Performance overlay:** left controller secondary button. Shows frame time and draw calls in the top-right corner.
- **Haptics (unverified):** a pulse on grab and a stronger one on snap.

## Architecture

Scripts in `Assets/Scripts`:

| Script | Role |
|---|---|
| `Interaction/SocketAcceptanceRule.cs` | Logic. Select filter that accepts only objects tagged `SnapKey`. It has no XR input references. |
| `Interaction/SocketFeedbackVisuals.cs` | Visuals. Tints the socket from its hover and select state, asking the rule what is accepted. |
| `Interaction/InteractionHaptics.cs` | XR output. Sends haptic pulses on grab and snap. |
| `Performance/PerformanceOverlay.cs` | Reads frame time and draw calls, and handles its own toggle through an `InputActionReference`. |
| `UI/LightPanelControls.cs` | Logic. Light actions called by the panel's UI events. |

The XR Origin prefab depends on the XR Interaction Toolkit **Starter Assets** sample (`Assets/Samples/`), so keep it in the project.

## Status

- Haptics: unverified.
- Headset: untested.
- Standalone build starting on a headset: unverified.
- The XR Device Simulator is placed in the scene, so it is also part of a build. Disable it before testing on a headset.
- Draw calls currently read `0` in the overlay. The counter also exists only in the Editor and development builds.
