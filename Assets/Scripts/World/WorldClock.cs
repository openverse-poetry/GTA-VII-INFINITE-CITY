using System; using UnityEngine;
namespace InfiniteCity.World {
 [DisallowMultipleComponent] public sealed class WorldClock:MonoBehaviour {
  [SerializeField,Range(0,23)] private int hour=8; [SerializeField,Range(0,59)] private int minute=0; [SerializeField,Min(.01f)] private float realSecondsPerGameMinute=1;
  private float accumulator; public int Hour=>hour; public int Minute=>minute; public event Action<int,int> MinuteChanged;
  private void Update(){accumulator+=Time.deltaTime;while(accumulator>=realSecondsPerGameMinute){accumulator-=realSecondsPerGameMinute;AdvanceMinute();}}
  public void SetTime(int h,int m){hour=((h%24)+24)%24;minute=((m%60)+60)%60;MinuteChanged?.Invoke(hour,minute);}
  private void AdvanceMinute(){minute++;if(minute>=60){minute=0;hour=(hour+1)%24;}MinuteChanged?.Invoke(hour,minute);}
  public string ToClockString()=>hour.ToString("00")+":"+minute.ToString("00");
 }
}