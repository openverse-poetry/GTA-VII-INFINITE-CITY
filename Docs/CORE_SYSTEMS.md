# Core gameplay systems

This Unity desktop project uses small gameplay services with explicit boundaries between game rules, scene objects and presentation.

## Persistence
`SaveGameService` writes serializable DTOs to `Application.persistentDataPath`, wraps them in a schema-versioned envelope and validates payload bytes with SHA-256. It retains a previous save as a recovery copy. DTOs must follow Unity JsonUtility constraints: serializable fields, arrays/lists and supported primitive values; dictionaries and live scene references are not supported.

## Missions
`MissionRuntime` stores objective definitions and prerequisite IDs. Progress is clamped to each objective's required count; completed objectives cannot be credited again. Configure unique objective IDs and ensure prerequisite references point to existing objectives.

## Economy
`Wallet` stores integer currency to avoid floating-point rounding. Each mutation requires a stable transaction ID, so retrying the same purchase/reward cannot apply it twice. Negative balances and arithmetic overflow are rejected.

## Vehicles
`VehicleDamageModel` separates engine, body and tire condition. Collision adapters provide impact speed, local-space impact point and mass factor. The model exposes health snapshots for save/load and emits events for UI, audio and VFX adapters.

## Interaction
`InteractionScanner` throttles raycasts and finds parent components implementing `IWorldAction`. It owns the interaction key; individual interactables should not poll input themselves.

## Scene integration
- Add services to the relevant persistent/player/vehicle objects.
- Assign the camera, actor and collision layers in the Inspector.
- Use serializable profile DTOs rather than serializing scene objects.
- Choose one input backend consistently. The scanner currently uses Unity's legacy Input API.
- Add Edit Mode and Play Mode tests before shipping. The repository has not yet been compiled in Unity.
