# Modular building assembly

ProceduralBuildingAssembler combines artist-authored facade segments, corners, entrances, roof modules and rooftop equipment. BuildingVariationPlanner supplies deterministic values from a stable building ID and profile seed.

## Authoring contract

- Facade segments face local +Z and use a bottom-centre pivot.
- Segment visible width should match BuildingModuleSet.segmentWidth.
- Corner modules cover facade seams and span the intended building height.
- Entrance and roof prefabs use pivots at ground level and roof level respectively.
- Keep shared meshes/materials in prefabs. Do not duplicate texture files per generated instance.
- Stable IDs from parcel/building data ensure the same profile and ID produce the same plan.

## Runtime use

Assign a BuildingVariationProfile, BuildingModuleSet and stable ID, then call Build() or enable buildOnStart. For world generation, call Configure(profile, modules, parcelId) before Build().

The assembler is a prototype. It does not generate interior floor plans, guarantee architectural code compliance, create collision meshes, or author missing art. Validate module pivots, renderer bounds and scale in representative scenes.
