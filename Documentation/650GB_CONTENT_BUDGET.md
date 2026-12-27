# 650 GB total content ceiling

650 GB is a hard project-wide ceiling, not a target to fill with raw images. It includes the installed player, shared environment assets, audio, animation, cinematics, localization, optional regional packs and update headroom. Keep source art and build caches outside the shipping install.

## Proposed allocation

| Content group | Ceiling |
|---|---:|
| World geometry, buildings, props and materials | 180 GB |
| Character, animal and vehicle meshes, rigs and animation | 105 GB |
| Textures, decals, atlases and environment scans | 150 GB |
| Audio, dialogue, music and ambience | 70 GB |
| Missions, cinematics, UI and localization | 35 GB |
| Regional variants and optional high-resolution packs | 60 GB |
| Patch/update headroom and manifests | 50 GB |
| **Total** | **650 GB** |

These are planning caps, not measured repository or build sizes. Actual compressed size must be measured from platform builds.

## Texture policy

- Hero assets may use 4K or higher only where screen coverage and viewing distance justify it.
- Common props and building materials use shared tiling materials, trim sheets, atlases and decals.
- Distant buildings use lower mip levels and simplified material sets.
- Reuse authored textures across many meshes with material variation; do not make a unique 4K image for every instance.
- Prefer platform texture compression and mip streaming where supported.
- Keep source photographs, scans and layered source files in a separate source-art store; ship only optimized derivatives.
- Every externally sourced photo/model/audio file needs a provenance record and redistribution license.

## Variety without per-instance megabytes

Procedural identities combine authored facade modules, floor counts, window layouts, color/material variants, entrances, roof modules, signs and deterministic seeds. This increases the number of distinct building outcomes without duplicating complete meshes or textures. The runtime assembler requires artists to author compatible modular prefabs; it does not create photoreal assets from nothing.

## Measurement gates

1. Build a clean player for every target platform.
2. Measure compressed install size and optional download packs.
3. Record peak resident texture memory and peak streamed asset memory separately.
4. Test cold-cache streaming while moving quickly between world sectors.
5. Keep update headroom; do not count source-art archives as installed game content.
6. Recalculate this table from actual build reports, not estimates.

## Current implementation status

This document is a target budget. The repository does not yet contain a 650 GB content library or a validated shipping build. The modular assembler and texture estimator are infrastructure; real prefab libraries, texture sets, licenses and performance validation remain production work.
