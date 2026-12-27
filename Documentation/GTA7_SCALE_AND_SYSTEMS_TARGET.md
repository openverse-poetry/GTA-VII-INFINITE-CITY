# GTA VII — scale target and production rules

## Project target
The project's ambition is a world and systems sandbox substantially larger than a conventional single-city open-world game. The requested target is 2–2.5x GTA VI's eventual installed footprint and a much broader set of interacting mechanics. This is a project aspiration, not a verified comparison: GTA VI final content size, platforms, compression and install requirements are not a stable benchmark until official release specifications are available.

## Do not confuse size with quality
- No dummy files, repeated assets, or arbitrary padding to inflate repository size.
- Track source assets, imported assets, generated content and build output separately.
- Use Addressables/AssetBundles for optional regions and high-resolution texture packs.
- Use Git LFS or an external asset store for large licensed binary assets; keep code, metadata and source manifests in Git.
- Every content record needs provenance, license, import status and validation status.

## Required connected systems
1. World streaming and regional city catalog.
2. Buildings, interiors, destruction and persistent state.
3. Vehicles, ownership, traffic, repair and fuel.
4. Economy, inventory, shops, crafting and property.
5. Mission graph, world events and dynamic NPC schedules.
6. Police, witnesses, evidence, legal consequences and reputation.
7. Ecosystem, wildlife population, animal needs, pets and habitat response.
8. Weather, seasons, time, water and environmental simulation.
9. Save migration and deterministic world-state restoration.
10. Accessibility, input, settings, performance budgets and automated tests.

## Wildlife mechanics added in this phase
- Inventory capacity, item stacking, mass limits, save/restore.
- Pickup-to-inventory transaction.
- Wildlife harvest law evaluation with protected species, restricted zones, seasons, permits and quotas.
- Population ledger with losses, births, recovery and serializable save data.

## Scale and validation gates
A feature is not complete until it has:
- runtime implementation,
- authored content/assets,
- UI and player feedback,
- save/load support,
- tests and performance budget,
- platform validation.

## Animation target
The 1.2–3 million requested figure must be tracked as a breakdown of authored clips, validated retargets, parameterized variants, controller transitions and procedural motion. Do not claim all variants are shipped clips.

## Current honest status
This repository is a Unity prototype foundation. It is not a finished AAA game, does not yet contain a complete photorealistic world, and has not been validated as a 2–2.5x GTA VI production. The target requires a multi-year team-scale content pipeline and platform build process.