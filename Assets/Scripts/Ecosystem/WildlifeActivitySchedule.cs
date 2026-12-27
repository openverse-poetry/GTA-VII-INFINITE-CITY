using UnityEngine;
namespace InfiniteCity.Ecosystem {
[CreateAssetMenu(menuName="Infinite City/Ecosystem/Activity Schedule")]
public sealed class WildlifeActivitySchedule:ScriptableObject {
 [Range(0,24)] public float dawnStart=5,dawnEnd=9,dayStart=9,dayEnd=17,duskStart=17,duskEnd=21;
 [Range(0,1)] public float dawnWeight=1,dayWeight=1,duskWeight=1,nightWeight=1;
 public float GetActivityWeight(float hour){
  hour=Mathf.Repeat(hour,24f);
  if(hour>=dawnStart&&hour<dawnEnd)return dawnWeight;
  if(hour>=dayStart&&hour<dayEnd)return dayWeight;
  if(hour>=duskStart&&hour<duskEnd)return duskWeight;
  return nightWeight;
 }
}
}