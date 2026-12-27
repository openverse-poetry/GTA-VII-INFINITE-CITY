# GTA VII — INFINITE CITY 3D

A standalone browser-based 3D open-world prototype. Independent fan project; not affiliated with Rockstar Games and does not include GTA assets.

## Run locally
Requires Python 3 and an internet connection for Three.js and cannon-es CDN modules.

```bash
python -m http.server 8000
```
Open http://localhost:8000 and click **START GAME**.

## Controls
- WASD: move / drive
- Mouse: third-person camera (click game to capture pointer)
- E: enter or exit the nearest vehicle
- Shift: sprint
- Space: handbrake
- Esc: pause

## Features
- Three.js 3D scene, third-person follow camera, ACES tone mapping and soft shadows
- Procedurally generated city blocks, roads, parks, palms and skyline
- Dynamic day/night lighting and atmospheric fog
- cannon-es rigid-body vehicle collisions, acceleration, steering, braking and inertia
- On-foot movement, vehicle enter/exit, mission markers, rewards, minimap and local save

## Scope of this release
Version 1.0.0 is a compact playable browser game, not a AAA-scale commercial release. Vehicle handling is arcade-style, traffic and pedestrians are limited, and there are no full interiors, voice acting, cinematic campaign or multiplayer.

## Project structure
- `index.html` — game shell and UI
- `src/style.css` — HUD and menus
- `src/game.js` — 3D world, physics and gameplay
