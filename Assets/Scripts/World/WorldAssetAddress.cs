using UnityEngine;
namespace InfiniteCity.World {
[CreateAssetMenu(menuName="Infinite City/World/Asset Address")]
public sealed class WorldAssetAddress:ScriptableObject {
 public string address,contentGroup,regionId,assetType,licenseId,sourceRecord;
 public long estimatedBytes;
 public bool highResolution,requiresAttribution,approvedForDistribution;
}
}