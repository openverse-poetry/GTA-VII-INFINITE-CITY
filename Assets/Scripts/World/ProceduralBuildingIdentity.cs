using UnityEngine;
namespace InfiniteCity.World {
[DisallowMultipleComponent]
public sealed class ProceduralBuildingIdentity:MonoBehaviour {
 [SerializeField] string buildingId,styleId;
 [SerializeField] int seed,facadeVariant,windowVariant,floorCount;
 public string BuildingId=>buildingId; public string StyleId=>styleId;
 public int Seed=>seed; public int FacadeVariant=>facadeVariant; public int WindowVariant=>windowVariant; public int FloorCount=>floorCount;
 public void Initialize(string id,string style,int value,int facade,int windows,int floors) {
  buildingId=id;styleId=style;seed=value;facadeVariant=facade;windowVariant=windows;floorCount=floors;
 }
}
}