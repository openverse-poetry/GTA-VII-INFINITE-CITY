using UnityEngine;
namespace InfiniteCity.World {
 public sealed class DayNightCycle:MonoBehaviour {
  [SerializeField] private Light sun; [SerializeField,Min(1)] private float fullDayMinutes=24f; [SerializeField] private Gradient ambientLight; [SerializeField] private AnimationCurve sunIntensity=AnimationCurve.EaseInOut(0,0,1,1); [SerializeField,Range(0,1)] private float timeOfDay=0.25f;
  private void Update(){timeOfDay=Mathf.Repeat(timeOfDay+Time.deltaTime/(fullDayMinutes*60f),1f);float angle=timeOfDay*360f-90f;if(sun!=null){sun.transform.rotation=Quaternion.Euler(angle,170,0);sun.intensity=sunIntensity.Evaluate(Mathf.Clamp01(Mathf.Sin(timeOfDay*Mathf.PI)));}if(ambientLight!=null)RenderSettings.ambientLight=ambientLight.Evaluate(timeOfDay);}
  public void SetTime(float normalized){timeOfDay=Mathf.Repeat(normalized,1f);}
 }
}