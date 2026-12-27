using UnityEngine;
namespace InfiniteCity.Ecosystem {
public sealed class AnimalNeeds:MonoBehaviour {
[SerializeField,Range(0,100)] float hunger,thirst,fatigue,stress;
public float Hunger=>hunger; public float Thirst=>thirst; public float Fatigue=>fatigue; public float Stress=>stress;
public void Simulate(float minutes,bool food,bool water,bool resting) {
float d=Mathf.Max(0,minutes);
hunger=Mathf.Clamp(hunger+d*.8f-(food?d*3:0),0,100);
thirst=Mathf.Clamp(thirst+d*1.1f-(water?d*4:0),0,100);
fatigue=Mathf.Clamp(fatigue+d*.4f-(resting?d*2:0),0,100);
stress=Mathf.Clamp(stress-d*.5f,0,100);
}
public void AddStress(float value)=>stress=Mathf.Clamp(stress+value,0,100);
}}