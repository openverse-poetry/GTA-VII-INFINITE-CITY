# Infinite City — expanded gameplay systems

This update adds a focused set of Unity runtime components, structured data catalogs, and implementation guides.

## Added runtime areas
- Traffic lanes, traffic lights, and simple traffic vehicle movement.
- District volumes and district tracking.
- Player stamina and footstep audio.
- Crime reports and patrol routes.
- Mission definitions and a mission journal.
- Shop stock, weather, ambience, checkpoints, and world interactions.
- Object pooling, scene transitions, spawn-point lookup, and AI perception helpers.

## Important integration notes
These components are source modules, not a preassembled game. Create scenes, prefabs, input bindings, NavMesh data, materials, audio clips, and UI references in Unity. Some scripts use Unity's legacy Input Manager; projects using only the Input System package need an input adapter or updated project settings. Runtime behaviour must be validated in the target Unity editor.

## Data catalogs
JSON catalogs are starter content and should be validated against gameplay-specific schemas before being loaded by production systems.

## Recommended next steps
1. Open the project in the documented Unity LTS version.
2. Resolve package and API compatibility warnings.
3. Create a bootstrap scene and wire the core services.
4. Add prefabs, materials, models, audio, and navigation data.
5. Run edit-mode and play-mode tests on Windows builds.
