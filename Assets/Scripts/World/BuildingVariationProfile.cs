using UnityEngine;
namespace InfiniteCity.World {
[CreateAssetMenu(menuName="Infinite City/World/Building Variation Profile")]
public sealed class BuildingVariationProfile:ScriptableObject {
 [System.Serializable] public struct FacadeSet { public string styleId; public GameObject[] modules; [Range(0,1)] public float weight; }
 public FacadeSet[] facadeSets;
 public GameObject[] roofModules,entranceModules,balconyModules,signageModules;
 public Vector2Int floors=new Vector2Int(2,30);
 public Vector2 footprint=new Vector2(12,28);
 public Vector2 floorHeight=new Vector2(2.8f,4.2f);
 public Vector2Int facadeColorVariants=new Vector2Int(4,24);
 public Vector2Int windowLayouts=new Vector2Int(2,12);
 public int seed=73191;
 public bool allowMirroring=true,allowRoofEquipment=true,allowFacadeWear=true;
 public int GetVariantBudget() {
  long facades=Mathf.Max(1,facadeColorVariants.y);
  long windows=Mathf.Max(1,windowLayouts.y);
  long floors=Mathf.Max(1,floors.y-floors.x+1);
  long modules=Mathf.Max(1,facadeSets==null?1:facadeSets.Length);
  return (int)Mathf.Min(int.MaxValue,facades*windows*floors*modules);
 }
}
}