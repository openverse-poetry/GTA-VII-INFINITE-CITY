# Playable greybox prototype

## Generate the scene
1. Open this repository with a Unity Editor version compatible with the project's ProjectSettings.
2. Wait for script compilation.
3. Select **GTA VII → Build Playable City Prototype**.
4. Open `Assets/Scenes/InfiniteCityPrototype.unity` and press Play.

The editor builder creates a deterministic greybox district from built-in primitives: road corridors, building blocks, a player controller, a follow camera, cash pickups, a HUD and session services. This is intentional blockout geometry, not final art.

## Controls
- WASD: move
- Left Shift: sprint
- Space: jump
- Mouse: orbit camera
- Escape: release mouse; Resume button locks it again
- E: interact (when an interactable is in front)

## Current limitations
The greybox builder is a foundation for iteration, not a finished open-world game. Vehicle handling, pedestrian navigation, mission content, police dispatch prefabs, audio, animation, polished UI, save-profile wiring and optimized streaming still require scene assets and integration. The builder requires the Unity Editor and has not been executed in this environment.
