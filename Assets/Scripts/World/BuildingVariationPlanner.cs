using System;
using UnityEngine;
namespace InfiniteCity.World {
public static class BuildingVariationPlanner {
 public struct Plan { public int seed,floors,facadeVariant,windowVariant,roofIndex,entranceIndex; public float width,depth,floorHeight; public bool mirrored; public string styleId; }
 public static Plan Create(BuildingVariationProfile profile,string stableBuildingId) {
  if(!profile)throw new ArgumentNullException(nameof(profile));
  int seed=StableHash(stableBuildingId,profile.seed);var r=new System.Random(seed);
  var plan=new Plan{seed=seed,floors=r.Next(profile.floors.x,Mathf.Max(profile.floors.x+1,profile.floors.y+1)),width=Range(r,profile.footprint.x,profile.footprint.y),depth=Range(r,profile.footprint.x,profile.footprint.y),floorHeight=Range(r,profile.floorHeight.x,profile.floorHeight.y),facadeVariant=r.Next(profile.facadeColorVariants.x,Mathf.Max(profile.facadeColorVariants.x+1,profile.facadeColorVariants.y+1)),windowVariant=r.Next(profile.windowLayouts.x,Mathf.Max(profile.windowLayouts.x+1,profile.windowLayouts.y+1)),roofIndex=Index(r,profile.roofModules),entranceIndex=Index(r,profile.entranceModules),mirrored=profile.allowMirroring&&r.NextDouble()>.5};
  if(profile.facadeSets!=null&&profile.facadeSets.Length>0){int i=WeightedIndex(r,profile.facadeSets);plan.styleId=profile.facadeSets[i].styleId;}return plan;
 }
 static int StableHash(string value,int salt){unchecked{int h=2166136261.GetHashCode()^salt;if(string.IsNullOrEmpty(value))return h;for(int i=0;i<value.Length;i++){h^=value[i];h*=16777619;}return h;}}
 static float Range(System.Random r,float a,float b)=>(float)(a+r.NextDouble()*(b-a));
 static int Index(System.Random r,GameObject[] a)=>a==null||a.Length==0?-1:r.Next(a.Length);
 static int WeightedIndex(System.Random r,BuildingVariationProfile.FacadeSet[] a){float total=0;foreach(var x in a)total+=Mathf.Max(0,x.weight);if(total<=0)return r.Next(a.Length);double pick=r.NextDouble()*total;for(int i=0;i<a.Length;i++){pick-=Mathf.Max(0,a[i].weight);if(pick<=0)return i;}return a.Length-1;}
}
}