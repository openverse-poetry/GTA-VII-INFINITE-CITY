# Animal animation and real-photo pipeline

## What is implemented
- A per-species animation profile that declares available locomotion modes and variation ranges.
- An Animator driver that maps NavMeshAgent velocity into normalized locomotion and speed parameters.
- Activity schedule data for dawn/day/dusk/night weighting.
- A population-budget profile for near, mid and distant simulation tiers.
- A ScriptableObject record for sourced wildlife observations and photo attribution.
- A photo metadata policy that blocks unverified images from being treated as production-ready.

## Animator controller contract
Create an Animator Controller with float parameters matching the profile defaults:
- `Locomotion`: 0 idle to 1 full locomotion.
- `Speed`: world-space agent speed in metres/second.
- `Alert`: normalized alertness.
- `Action`: trigger for authored one-shot actions.

The driver does not create animation clips or an Animator Controller. Author clips for each rig and map them in the controller. Use retargeting only after validating skeleton proportions and contact poses.

## Building toward 1.2–3 million animation variants
The target is a combinatorial library, not millions of separately hand-keyed clips. Track the counts honestly:
1. Base authored clips by species rig and behavior.
2. Retargeted clips validated per compatible skeleton family.
3. Parameterized variants (speed, stride, turn radius, head look, gait phase).
4. Transition and blend combinations actually available in controllers.
5. Runtime procedural motion layers, measured separately from clips.

Never report a theoretical combination count as shipped animation assets. A valid shipped asset needs an actual clip/controller reference, rig compatibility, import settings and validation status.

## Real wildlife photographs
The JSON policy defines the metadata required for each image. Verify each file's license independently. Store source page, photographer, license, attribution and commercial/derivative permissions. Do not treat an observation's species identification as proof of image license or geographic occurrence.

## Performance tiers
- Near: full Animator, navigation, needs and perception.
- Mid: reduced decision frequency and simplified movement.
- Far: population statistics and migration/density representation; no per-animal GameObject required.

## Not yet included
No real photo files, authored animal clips, production rigs, Animator Controllers, or exhaustive species photo coverage are bundled by this commit. The current starter species list remains non-exhaustive.