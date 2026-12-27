# Infinite City — gameplay systems

This document describes the runtime systems added to the Unity project.

## World simulation

- **DayNightCycle** advances a configurable 24-hour clock, tracks the day number, updates the directional sun and ambient light, and publishes clock-change events. Use `SetTime(day, hour)` to restore a saved clock.
- **WorldEventDirector** schedules timed city events and exposes start/end events so traffic, shops, lighting, pedestrian density and mission availability can react without hard dependencies.
- **DistrictReputation** stores a bounded standing score for each named district and maps it to five standing bands. Other systems can subscribe to `StandingChanged`.

## Player progression and traversal

- **CheckpointService** persists checkpoint transforms per profile through PlayerPrefs and can move an actor to the saved checkpoint or fallback spawn.
- **CheckpointTrigger** activates a checkpoint when the Player-tagged actor enters its trigger volume.
- **VehicleFuelSystem** consumes fuel based on vehicle speed, prevents engine start when empty, and emits fuel/engine state events.
- **FuelStation** provides a trigger-based refuelling zone; hold the configured key while a vehicle is inside.

## Scene integration checklist

1. Add one `DayNightCycle` to the world root and assign a directional Light.
2. Add one `WorldEventDirector`; configure event definitions in the Inspector.
3. Add one `DistrictReputation` to the persistent session root.
4. Add one `CheckpointService` and assign a fallback spawn.
5. Put `CheckpointTrigger` on checkpoint volumes and assign the service reference.
6. Add `VehicleFuelSystem` to drivable vehicles with a Rigidbody. Add `FuelStation` to fuel-pump trigger volumes.
7. Subscribe UI, audio, traffic and mission systems to the public events rather than polling every frame.

## Runtime assumptions and validation

The scripts use Unity's built-in MonoBehaviour, Physics, PlayerPrefs and legacy Input Manager APIs, consistent with the existing prototype. The Player object must use the `Player` tag for checkpoint activation. Fuel stations require vehicle colliders to enter their trigger. Configure colliders and references in the Inspector.

These systems have been committed as source code. They have not yet been compiled or play-tested in the Unity Editor; scene references, input settings, physics layers and serialized values still require editor validation.


## ReleasePack modules

The repository now includes a 100-file gameplay module pack under `Assets/Scripts/ReleasePack`, grouped by world simulation, player controls, vehicles, AI, police, missions, interactions, economy, UI, save helpers and audio. These components are modular building blocks: attach them to appropriate scene objects and assign their serialized references in the Inspector.

The pack also includes a shared `ObjectiveCounter` support component used by mission trigger and objective relay scripts. TextMesh Pro is declared as a package dependency for the speedometer UI component.

**Integration status:** source files are committed. The scripts have not yet been imported, compiled, or play-tested in Unity. Some modules require scene references, tags, layers, colliders, prefabs, input bindings or UI references before use. This pack is not a finished game build and does not include final art, animation, audio content or a Windows executable.
