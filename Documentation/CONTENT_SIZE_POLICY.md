# Content Size and Asset Policy

The target of hundreds of megabytes should come from useful, reviewable game content—not padding.

## Acceptable sources of growth

- Original meshes, textures, materials, animation clips, audio, and authored environment assets.
- Procedurally generated source assets with deterministic seeds and documented generation settings.
- Tested gameplay systems and content data that actually drives runtime behavior.
- Build artifacts and platform bundles stored as release artifacts rather than committed to normal Git history.

## Storage rules

- Keep source code, small configuration files, profiles, and generator scripts in Git.
- Use Git LFS for large binary source assets after checking repository LFS quota and collaborator access.
- Do not commit generated Library, Temp, Obj, Logs, or local build caches.
- Do not add repeated or random data files solely to reach a byte target.
- Keep third-party assets under their license and record attribution.

## Milestone accounting

Report three separate values: tracked source-tree bytes, LFS object bytes, and downloadable build size. They are different measurements and must not be added together without explanation.
