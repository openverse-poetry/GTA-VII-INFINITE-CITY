using UnityEngine;
namespace InfiniteCity.Traffic {
 public sealed class TrafficLightController:MonoBehaviour {
  public enum Signal { Red, RedAmber, Green, Amber }
  [SerializeField] private Renderer[] lamps; [SerializeField] private Material red,amber,green; [SerializeField,Min(.1f)] private float redDuration=8,greenDuration=10,amberDuration=2; [SerializeField] private bool startGreen;
  public Signal Current {get;private set;} private float timer;
  private void OnEnable(){Current=startGreen?Signal.Green:Signal.Red;timer=Duration(Current);Apply();}
  private void Update(){timer-=Time.deltaTime;if(timer>0)return;Current=Next(Current);timer=Duration(Current);Apply();}
  private Signal Next(Signal s)=>s==Signal.Red?Signal.RedAmber:s==Signal.RedAmber?Signal.Green:s==Signal.Green?Signal.Amber:Signal.Red;
  private float Duration(Signal s)=>s==Signal.Green?greenDuration:s==Signal.Amber?amberDuration:s==Signal.RedAmber?1f:redDuration;
  private void Apply(){Material m=Current==Signal.Green?green:Current==Signal.Amber?amber:red;foreach(var lamp in lamps)if(lamp!=null)lamp.sharedMaterial=m;}
 }
}