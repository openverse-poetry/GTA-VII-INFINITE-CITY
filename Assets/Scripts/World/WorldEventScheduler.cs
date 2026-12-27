using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.World {
 [DisallowMultipleComponent] public sealed class WorldEventScheduler:MonoBehaviour {
  [Serializable] public sealed class ScheduledEvent { public string id; [Min(0)] public float delaySeconds=30; [Min(0)] public float repeatSeconds; public bool enabled=true; }
  [SerializeField] private ScheduledEvent[] events; private readonly Dictionary<string,float> due=new(); public event Action<string> EventTriggered;
  private void OnEnable(){due.Clear();if(events==null)return;foreach(var e in events)if(e!=null&&e.enabled&&!string.IsNullOrWhiteSpace(e.id)&&!due.ContainsKey(e.id))due.Add(e.id,Time.time+e.delaySeconds);}
  private void Update(){if(events==null)return;foreach(var e in events){if(e==null||!e.enabled||!due.TryGetValue(e.id,out float time)||Time.time<time)continue;EventTriggered?.Invoke(e.id);if(e.repeatSeconds<=0)due.Remove(e.id);else due[e.id]=Time.time+e.repeatSeconds;}}
  public void Schedule(string id,float delay){if(string.IsNullOrWhiteSpace(id))return;due[id]=Time.time+Mathf.Max(0,delay);}
  public bool Cancel(string id)=>due.Remove(id);
 }
}