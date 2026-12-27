using UnityEngine;
namespace InfiniteCity.World {
[CreateAssetMenu(menuName="Infinite City/World/Building Module Set")]
public sealed class BuildingModuleSet : ScriptableObject {
 [Header("Facade modules face local +Z, pivot at bottom centre")]
 public GameObject[] facadeSegments,cornerModules,entranceModules,roofModules,rooftopEquipment;
 [Min(.5f)] public float segmentWidth=4f;
 [Min(1f)] public float defaultFloorHeight=3.2f;
 [Min(1f)] public float defaultBuildingDepth=12f;
 public bool addRoofEquipment=true;
}
}