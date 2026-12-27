# Photorealistic content at extreme scale

## Reality check on image counts
A million unique 4K images is not a useful production target by itself. A single uncompressed 4096x4096 RGBA8 image is 64 MiB before mipmaps; one million would be roughly 61 TiB before compression and derived data. A real-time game should not load anything close to that simultaneously. High-resolution source imagery belongs in a controlled source archive; runtime assets need compression, mipmaps, streaming and region-based delivery.

## Content model
- Unique authored building kits and facade families.
- Seeded building identities that select a stable combination of modules and facade parameters.
- Unique interiors only where gameplay requires them; reusable room kits elsewhere.
- Wildlife species records plus individual appearance/age/sex/condition variants.
- Real-world reference photos stored as licensed source material, not automatically shipped as textures.
- PBR materials derived from approved scans or authored sources, with source and license metadata.

## Image tiers
- Hero assets: 4K/8K source where close inspection justifies it.
- Standard assets: 2K.
- Distant assets: 512–1K or baked impostors.
- Generate mipmaps and platform-specific compressed outputs; stream only needed mip levels.
- Do not use a 4K image for every window, leaf, insect or repeated prop. Use atlases, trim sheets, tiling materials, decals and procedural variation.

## Addressable content layout
Split by region, district and content family. Load bundles asynchronously and release them when sectors unload. Avoid a single monolithic asset bundle. Keep binary source art outside ordinary Git history; use Git LFS or an external content store with manifests.

## Scale honesty
A procedural seed does not equal a unique handcrafted building asset. A combination count is not a count of shipped models. Record separately:
- unique source meshes,
- validated modular combinations,
- unique material/texture sets,
- generated world instances,
- licensed photographic references,
- animation clips and validated retargets.

## Current implementation in this phase
- Stable seeded building variation planner.
- Per-building identity metadata.
- GPU instanced prop batch with 1023-instance chunks.
- World content budget asset for simulation and texture tiers.
- Asset-address metadata with provenance and license fields.

This is infrastructure, not a delivered million-building photorealistic asset library. Actual models, texture sets, scans and photo files still need to be sourced, authored, imported and validated.