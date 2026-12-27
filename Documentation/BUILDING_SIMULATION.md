# Building simulation and full-access interiors

## Design target
Every authored building in the world is assigned an interior archetype and an access profile. There are no permanently fake "enterable" doors: each entrance resolves to an open, locked, reinforced or breached state.

## Entry loop
- Open: walk through and load/activate the interior.
- Locked: use an authored key, complete a lockpicking interaction, or force the door.
- Reinforced: requires a matching key/tool or a higher force threshold configured by the door.
- Breached: the blocking collider is disabled and the doorway remains traversable.

Lockpicking progress is driven by an interaction minigame; the door component only accepts validated progress. Do not bind a real-world lockpicking tutorial to this mechanic.

## Interior content
Each building has a BuildingArchetype and a BuildingInterior. Rooms contain authored content references, searchable containers, NPC spawn points, evidence, loot and mission hooks. Search state is persistent for the lifetime of the interior component; connect it to the save system before shipping.

## Destruction model
BuildingDamagePart supports decorative, furniture, window, partition and load-bearing roles. Non-structural parts can spawn debris and disable collision. Load-bearing pieces report damage but are not automatically deleted. BuildingIntegrity evaluates structural loss and fires a collapse event when the configured threshold is crossed. A production collapse system must calculate support connectivity and debris safety before enabling full collapse.

## Streaming and performance
- Keep the exterior shell and interior as separate streamable roots.
- Activate interiors on entry and unload only when no player, mission or NPC references them.
- Use pooled debris, distance-based simulation and deterministic damage state replication.
- Save persistent changes: broken doors, destroyed props, searched rooms and structural damage.
- For multiplayer, replicate authoritative damage events, not every debris transform.

## Content requirements
The 30-city catalog is only the regional index. Each building still needs a unique or archetype-driven floor plan, authored room dressing, navigation, lighting, audio, residents and interaction data. Use original assets or appropriately licensed source data.

## Current implementation boundary
This commit adds reusable runtime components and data structures. It does not magically create interiors for all existing buildings, author thousands of floor plans, implement a lockpick UI, wire save persistence, or provide a finished physically simulated collapse solver. Those are subsequent integration tasks.
