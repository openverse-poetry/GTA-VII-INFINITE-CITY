using UnityEngine;
namespace InfiniteCity.World {
[CreateAssetMenu(menuName="Infinite City/World/Content Budget")]
public sealed class WorldContentBudget:ScriptableObject {
 [Header("Simulation radii (metres)")]
 [Min(1)] public float fullDetailRadius=150,mediumDetailRadius=700,farRepresentationRadius=4000;
 [Header("Per-frame budgets")]
 [Min(0)] public int maxFullActors=64,maxMediumActors=400,maxVisibleBuildingInteriors=8,maxNewAssetLoads=6;
 [Header("Texture budgets (MB)")]
 [Min(64)] public int textureMemoryBudgetMb=2048;
 [Min(1)] public int maximumHeroTextureSize=4096,maximumStandardTextureSize=2048,maximumDistantTextureSize=512;
 [Header("Streaming")]
 [Min(.05f)] public float sectorRefreshSeconds=.5f;
 public bool enableDistantPopulationRepresentation=true;
 public bool enableOcclusionCulling=true;
 public bool enableTextureMipStreaming=true;
}
}