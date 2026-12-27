# Art and audio asset intake

## Required metadata per asset
- Stable ID and human-readable name
- Asset category and owning gameplay system
- Original author/source and license proof
- Source file and exported runtime file
- Physical scale and pivot convention
- Texture dimensions, color space and compression profile
- Mesh LODs, collision mesh and occlusion settings where applicable
- Audio sample rate, channel layout, loudness target and loop metadata where applicable
- Validation status and reviewer

## Import conventions
Use meters, Y-up world coordinates, consistent forward axes, and named material slots. Keep source textures in a source-art folder and runtime textures in the project import pipeline. Avoid applying destructive compression to source files. Build platform-specific texture/audio variants from reproducible settings.

## Review checklist
- [ ] License is compatible with the project distribution.
- [ ] Scale and orientation are correct in the greybox test scene.
- [ ] Materials use the intended shader and color space.
- [ ] Collision and LODs are tested at gameplay camera distances.
- [ ] Asset memory and disk cost are recorded.
- [ ] No embedded third-party proprietary game assets.
