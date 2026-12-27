# Procedural City Block Generator

This tool creates a deterministic, editable Unity greybox city from a profile asset. It is intended for layout iteration and gameplay prototyping, not as a substitute for finished environment art.

## Requirements

- Unity 2022.3.20f1 (the editor version recorded in this repository).
- The project must compile before the menu item can be used.

## Setup

1. In the Project window choose **Create → Infinite City → World → City Layout Profile**.
2. Select the new profile and tune the grid, road, building, and street-furniture values.
3. Select the profile asset.
4. Run **Infinite City → World → Generate City From Profile**.
5. Save the scene under a descriptive name such as `Assets/Scenes/Generated/City_Greybox_01.unity`.

The generator replaces the scene object named `GENERATED_CITY`. Save a copy of the scene before regenerating if you have hand-authored content beneath that object.

## What it creates

- A centered, deterministic rectangular road grid.
- Sidewalk/block pads with configurable dimensions.
- Randomized building massing constrained to each block.
- Optional repeated street-light poles.
- Stable output for the same profile seed, making layout changes reviewable.

All generated objects are ordinary Unity GameObjects with primitive colliders, so they can be used immediately for scale checks, navigation experiments, and traversal tests.

## Recommended first playable district

Start with an 8 × 8 grid, 110 m blocks, 18 m roads, and a 3 m sidewalk. Keep building heights below 72 m until the camera, streaming distance, and navigation budgets have been profiled. Generate separate scenes for industrial, residential, downtown, and waterfront districts rather than making one monolithic scene.

## Important limitations

- Buildings are placeholder masses; they have no authored facades, interiors, windows, props, or collision optimization.
- Street lights are visual poles only; no real-time light components are created.
- Road markings, intersections, traffic lanes, sidewalks ramps, vegetation, pedestrians, vehicles, and streaming-sector baking are future steps.
- The generator has not been run in Unity in this environment. Validate the output in the editor before treating it as production content.
