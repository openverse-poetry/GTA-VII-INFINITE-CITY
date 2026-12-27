using UnityEngine;
namespace InfiniteCity.World {
 public sealed class WeatherController:MonoBehaviour {
  public enum Weather { Clear, Cloudy, Rain, Fog }
  [SerializeField] private ParticleSystem rain; [SerializeField] private Light sun; [SerializeField] private Weather current; [SerializeField,Min(0)] private float transitionSpeed=1; private float targetIntensity=1;
  public Weather Current=>current;
  private void Update(){if(sun!=null)sun.intensity=Mathf.MoveTowards(sun.intensity,targetIntensity,transitionSpeed*Time.deltaTime);if(rain!=null){if(current==Weather.Rain&&!rain.isPlaying)rain.Play();else if(current!=Weather.Rain&&rain.isPlaying)rain.Stop();}}
  public void SetWeather(Weather value){current=value;targetIntensity=value==Weather.Clear?1f:value==Weather.Cloudy?.65f:value==Weather.Rain?.45f:.3f;RenderSettings.fog=value==Weather.Fog;RenderSettings.fogDensity=value==Weather.Fog?.025f:0f;}
 }
}