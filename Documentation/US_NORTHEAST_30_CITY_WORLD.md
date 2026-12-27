# Northeast USA — 30-city world region

## Scope
The first regional target is a 30-city Northeast / Mid-Atlantic cluster around New York City. The catalog is stored in WGS84 and uses a **1 Unity unit = 1 meter** world convention. Each record has its own planning extent in kilometers and district target.

## Import
1. Open the project in Unity 2022.3.20f1.
2. Run **Infinite City → World → Import Northeast 30-City Catalog**.
3. The importer creates `Assets/Data/World/USNortheastCityCatalog.asset`.

## Important geographic accuracy note
The city center coordinates are geographic reference points. The extent rectangles are initial world-production bounds, not official city limits or measured built-up-area polygons. The catalog is a production scaffold; it does not yet contain real street centerlines, parcels, terrain, building footprints, interiors, or detailed 1:1 city geometry.

## Full-scale production strategy
- Keep each city in a separate additive scene / world tile.
- Store roads, parcels, buildings, terrain and POIs as independently streamed sectors.
- Keep geographic coordinates in WGS84; convert to a local projected metric coordinate system per region before generating geometry.
- Use authoritative, appropriately licensed GIS sources for roads, elevation, hydrography, parcels and building footprints.
- Do not scale down the city to fit a single scene. Stream sectors around the player and retain full metric dimensions.
- Use original or properly licensed art assets. No GTA game assets are included.

## Initial city set
New York City, Philadelphia, Baltimore, Boston, Washington, Pittsburgh, Newark, Jersey City, Buffalo, Rochester, Yonkers, Syracuse, Albany, Allentown, Providence, Hartford, Bridgeport, Cambridge, Lowell, Worcester, Springfield (MA), New Haven, Stamford, Paterson, Elizabeth, Trenton, Wilmington, Reading, Scranton and Harrisburg.
