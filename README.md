# GTA VII — INFINITE CITY

Independent fan-made Unity/browser open-world project. Not affiliated with Rockstar Games and does not contain proprietary GTA assets.

## Expanded content pack
The expanded package contains **3,844 files** (approximately **311.3 MB** as a ZIP):
- 13 C# gameplay scripts and the original Unity project scaffold
- 14 base textures and 14 normal maps, plus 200 generated texture variants and 200 generated normal maps
- 6 base OBJ models and 500 generated low-poly urban props
- 10 WAV sound effects and 500 audio-event definitions
- 500 item/vehicle/weapon configuration records
- 500 side-mission definitions
- 500 world-sector manifests
- 500 district/world feature definitions
- project settings, prefabs, scene scaffold and technical documentation

## Download the expanded archive
The complete 311.3 MB ZIP is distributed separately from this Git repository:
**GTA_VII_3000_FILES.zip** — 3,844 files.

## Regenerate procedural content
Install Python 3, Pillow and NumPy, then run:
```bash
python Tools/generate_expanded_content.py --output GeneratedContent
```
The generator produces procedural texture/normal variants, OBJ props, item data, side missions, sector manifests, audio-event definitions and district data.

## Open in Unity
Use Unity 2022.3 LTS and add this folder through Unity Hub. The project is a large prototype/source foundation, not a finished AAA game. The City scene, placeholder prefabs, materials and gameplay references still require wiring and playtesting in the Unity Editor.

## Browser prototype
Run `python -m http.server 8000` from the repository root and open http://localhost:8000.

## Independence
All generated models, textures and sounds are procedural placeholders created for this project. No Rockstar source code, trademarks beyond descriptive project naming, or game assets are included.
