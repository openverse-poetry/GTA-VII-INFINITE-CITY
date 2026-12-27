# Regional ecosystem and world-item simulation

## Direction
Species and physical objects are data-driven definitions. Each city and biome can activate locally appropriate populations and item pools.

## Runtime foundation in this commit
- Species records cover taxonomy, origin, habitat, diet, seasonality, population density, movement and pet suitability.
- Wildlife agents make simple habitat-point decisions and react to nearby players.
- Population zones maintain a bounded active population for streaming.
- Animal needs track hunger, thirst, fatigue and stress.
- Harvest interactions expose an event endpoint for inventory, crafting, evidence and law integration.
- Pet ownership supports species marked suitable for keeping.
- World item definitions include category, mass, value, stack limit, pickup/use/damage flags and optional prefabs.

## Regional biodiversity
The starter catalog includes examples of mammals, birds, fish, reptiles, amphibians, insects, arachnids, introduced/feral species and domestic/captive exotic animals. It is not scientifically exhaustive and does not imply every species occurs in every city. Production records need scientific names, county-level occurrence, season windows, habitat polygons and conservation/legal status from authoritative datasets.

## Simulation constraints
Use population/particle or compute representations for insect swarms; do not run every insect as a full NavMesh agent. Keep animal populations habitat-driven and bounded. Captive exotic ownership needs care requirements and legal status. Protected wildlife must integrate with the game's law and consequence systems. Hunting and animal interactions are fictional gameplay systems, not real-world instructions.

## Remaining work
This commit does not include final animal models, rigs, animations, sounds, complete occurrence data, inventory UI, or fully integrated hunting/fishing/crafting/legal systems. It adds reusable runtime foundations and starter data only.
