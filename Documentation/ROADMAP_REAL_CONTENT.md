# Infinite City — production-scale roadmap

## Scope and honest sizing
The long-term ambition is a very large open-world game. A repository byte target is not a production milestone: the useful measures are playable districts, unique validated assets, mission hours, AI population, performance, and build quality. The 275.6 GB figure is a planning aspiration, not a verified GTA VI installation-size comparison and not a promise of current content.

## Production pillars
1. World: district layout, road graph, streamed sectors, interiors, landmarks, navigation and traversal.
2. Characters: player locomotion, animation graphs, crowds, schedules, reactions, dialogue and accessibility.
3. Vehicles: handling classes, suspension, damage, ownership, garages, traffic rules and service stations.
4. Gameplay: mission state machines, side activities, economy, property, inventory, crime and law response.
5. Presentation: physically based materials, authored meshes, LODs, lighting, weather, audio and cinematic cameras.
6. Engineering: automated tests, profiling budgets, deterministic save migration, build pipelines and crash diagnostics.

## Asset pipeline rules
- Every production asset must have an author/source, license, import settings, scale, collision policy, LOD policy and review status.
- Do not commit generated filler, duplicate files, or arbitrary padding to inflate repository size.
- Large binary art/audio should be versioned with Git LFS or a separately managed asset store; include source files and reproducible import settings where licensing permits.
- Use original or properly licensed assets. Do not copy proprietary GTA assets, maps, code, audio or trademarks.

## Streaming strategy
Use additive scenes or Addressables for district chunks. Keep persistent player/session services in a bootstrap scene. Stream sectors based on distance plus gameplay relevance; use hysteresis to avoid rapid load/unload oscillation. Never unload a sector containing the player, an active mission dependency, or a persistent owned property.

## Performance budgets to establish
Set target hardware first, then profile CPU, GPU, memory, disk streaming, draw calls, physics and crowd simulation in representative dense districts. Define separate budgets for low, recommended and high settings. Do not claim a frame-rate target until measured in a player build.

## Milestones
- M0: project opens, scripts compile, bootstrap and greybox scene run.
- M1: one complete vertical-slice district with traffic, pedestrians, interiors, police response and one mission chain.
- M2: repeatable asset pipeline, save migration, automated edit/play-mode tests and Windows CI build.
- M3: expand districts using measured content throughput and streaming budgets.
- M4: content-complete alpha, optimization, accessibility, localization, QA and release candidate.

## Current limitations
This repository is not an AAA game yet. It still needs authored art, a full city map, character/vehicle asset sets, animation content, mission writing, sound production, broad playtesting and a verified shipping build. The current code must be compiled and tested in the specified Unity editor before production use.
