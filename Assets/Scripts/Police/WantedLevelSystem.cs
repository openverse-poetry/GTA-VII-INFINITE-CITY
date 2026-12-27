using System; using UnityEngine;
namespace InfiniteCity.Police {
 public sealed class WantedLevelSystem:MonoBehaviour {
  [SerializeField,Range(0,5)] private int level; [SerializeField,Min(0)] private float decayDelay=20f,decayInterval=8f; private float lastCrimeTime,nextDecay;
  public int Level=>level; public event Action<int> LevelChanged;
  public void ReportCrime(int severity){int next=Mathf.Clamp(level+Mathf.Max(1,severity),0,5);lastCrimeTime=Time.time;nextDecay=lastCrimeTime+decayDelay;if(next!=level){level=next;LevelChanged?.Invoke(level);}}
  private void Update(){if(level<=0||Time.time<nextDecay||Time.time-lastCrimeTime<decayDelay)return;level--;nextDecay=Time.time+decayInterval;LevelChanged?.Invoke(level);}
  public void Clear(){if(level==0)return;level=0;LevelChanged?.Invoke(level);}
 }
}