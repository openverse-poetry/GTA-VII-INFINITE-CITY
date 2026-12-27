using System;
using UnityEngine;
namespace InfiniteCity.World {
[DisallowMultipleComponent]
public sealed class ProceduralBuildingAssembler : MonoBehaviour {
 [SerializeField] BuildingVariationProfile profile;
 [SerializeField] BuildingModuleSet modules;
 [SerializeField] string stableBuildingId="building-unassigned";
 [SerializeField] bool buildOnStart;
 [SerializeField] bool clearPreviousBuild=true;
 Transform generatedRoot;
 public string StableBuildingId { get { return stableBuildingId; } set { stableBuildingId=value; } }
 public void Configure(BuildingVariationProfile variation,BuildingModuleSet moduleSet,string id) { profile=variation;modules=moduleSet;stableBuildingId=id; }
 void Start(){if(buildOnStart)Build();}
 [ContextMenu("Build Procedural Building")]
 public void Build() {
  if(profile==null||modules==null) { Debug.LogWarning("Building profile or module set is missing.",this); return; }
  if(string.IsNullOrEmpty(stableBuildingId)) { Debug.LogWarning("A stable building ID is required.",this); return; }
  if(clearPreviousBuild&&generatedRoot!=null) DestroyGeneratedRoot();
  generatedRoot=new GameObject("GeneratedBuilding_"+stableBuildingId).transform;
  generatedRoot.SetParent(transform,false);
  var plan=BuildingVariationPlanner.Create(profile,stableBuildingId);
  var identity=GetComponent<ProceduralBuildingIdentity>();
  if(identity==null) identity=gameObject.AddComponent<ProceduralBuildingIdentity>();
  identity.Initialize(stableBuildingId,plan.styleId,plan.seed,plan.facadeVariant,plan.windowVariant,plan.floors);
  float floorHeight=plan.floorHeight>0?plan.floorHeight:modules.defaultFloorHeight;
  float width=Mathf.Max(modules.segmentWidth,plan.width),depth=Mathf.Max(modules.segmentWidth,plan.depth);
  int across=Mathf.Max(1,Mathf.CeilToInt(width/modules.segmentWidth));
  int along=Mathf.Max(1,Mathf.CeilToInt(depth/modules.segmentWidth));
  float actualWidth=across*modules.segmentWidth,actualDepth=along*modules.segmentWidth;
  for(int floor=0;floor<plan.floors;floor++) {
   float y=floor*floorHeight;
   BuildSide(floor,0,across,actualWidth,y,new Vector3(0,0,-actualDepth*.5f),0,plan);
   BuildSide(floor,1,along,actualDepth,y,new Vector3(actualWidth*.5f,0,0),90,plan);
   BuildSide(floor,2,across,actualWidth,y,new Vector3(0,0,actualDepth*.5f),180,plan);
   BuildSide(floor,3,along,actualDepth,y,new Vector3(-actualWidth*.5f,0,0),270,plan);
  }
  BuildCorners(actualWidth,actualDepth,plan.floors*floorHeight,plan);
  BuildEntrance(actualDepth,plan);
  BuildRoof(actualWidth,actualDepth,plan.floors*floorHeight,plan);
 }
 void BuildSide(int floor,int side,int count,float length,float y,Vector3 edge,float rotation,BuildingVariationPlanner.Plan plan) {
  var choices=modules.facadeSegments;if(choices==null||choices.Length==0)return;
  var random=new System.Random(unchecked(plan.seed+floor*7919+side*104729));
  float step=length/count;
  for(int i=0;i<count;i++) {
   var prefab=choices[random.Next(choices.Length)];if(prefab==null)continue;
   float offset=(i+.5f)*step-length*.5f;Vector3 local=edge;
   if(side==0||side==2)local.x=offset;else local.z=offset;local.y=y;
   var instance=Instantiate(prefab,generatedRoot);instance.name="Facade_F"+floor+"_S"+side+"_M"+i;
   instance.transform.localPosition=local;instance.transform.localRotation=Quaternion.Euler(0,rotation+(plan.mirrored?180:0),0);
   Vector3 scale=instance.transform.localScale;scale.x*=step/Mathf.Max(.001f,GetPrefabWidth(prefab));instance.transform.localScale=scale;
  }
 }
 float GetPrefabWidth(GameObject prefab) { var renderer=prefab.GetComponentInChildren<Renderer>();return renderer==null?modules.segmentWidth:Mathf.Max(.001f,renderer.bounds.size.x); }
 void BuildCorners(float width,float depth,float height,BuildingVariationPlanner.Plan plan) {
  var choices=modules.cornerModules;if(choices==null||choices.Length==0)return;
  var random=new System.Random(plan.seed^0x51A7);
  Vector3[] points={new Vector3(-width/2,0,-depth/2),new Vector3(width/2,0,-depth/2),new Vector3(width/2,0,depth/2),new Vector3(-width/2,0,depth/2)};
  for(int i=0;i<points.Length;i++) { var prefab=choices[random.Next(choices.Length)];if(prefab==null)continue;
   var go=Instantiate(prefab,generatedRoot);go.name="Corner_"+i;go.transform.localPosition=points[i];go.transform.localRotation=Quaternion.Euler(0,i*90,0);
   Vector3 scale=go.transform.localScale;scale.y*=height/Mathf.Max(.01f,GetPrefabHeight(prefab));go.transform.localScale=scale;
  }
 }
 float GetPrefabHeight(GameObject prefab) { var r=prefab.GetComponentInChildren<Renderer>();return r==null?modules.defaultFloorHeight:Mathf.Max(.01f,r.bounds.size.y); }
 void BuildEntrance(float depth,BuildingVariationPlanner.Plan plan) {
  var choices=modules.entranceModules;if(choices==null||choices.Length==0)return;
  int index=plan.entranceIndex<0?Math.Abs(plan.seed)%choices.Length:plan.entranceIndex%choices.Length;
  var prefab=choices[index];if(prefab==null)return;var go=Instantiate(prefab,generatedRoot);go.name="MainEntrance";go.transform.localPosition=new Vector3(0,0,-depth*.5f-.02f);
 }
 void BuildRoof(float width,float depth,float y,BuildingVariationPlanner.Plan plan) {
  var choices=modules.roofModules;if(choices!=null&&choices.Length>0) { int index=plan.roofIndex<0?Math.Abs(plan.seed)%choices.Length:plan.roofIndex%choices.Length;var prefab=choices[index];if(prefab!=null){var go=Instantiate(prefab,generatedRoot);go.name="Roof";go.transform.localPosition=new Vector3(0,y,0);} }
  if(!modules.addRoofEquipment||modules.rooftopEquipment==null||modules.rooftopEquipment.Length==0)return;
  var random=new System.Random(plan.seed^0x2F31);int count=random.Next(1,4);
  for(int i=0;i<count;i++){var prefab=modules.rooftopEquipment[random.Next(modules.rooftopEquipment.Length)];if(prefab==null)continue;var go=Instantiate(prefab,generatedRoot);go.name="RoofEquipment_"+i;go.transform.localPosition=new Vector3((float)(random.NextDouble()-.5)*width*.65f,y,(float)(random.NextDouble()-.5)*depth*.65f);go.transform.localRotation=Quaternion.Euler(0,(float)random.NextDouble()*360,0);}
 }
 void DestroyGeneratedRoot() { if(Application.isPlaying)Destroy(generatedRoot.gameObject);else DestroyImmediate(generatedRoot.gameObject);generatedRoot=null; }
}
}