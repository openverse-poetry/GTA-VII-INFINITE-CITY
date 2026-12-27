using System; using UnityEngine;
namespace InfiniteCity.Player {
 public sealed class StaminaComponent:MonoBehaviour {
  [SerializeField,Min(1)] private float maximum=100; [SerializeField,Min(0)] private float drainPerSecond=18,recoveryPerSecond=12; [SerializeField,Min(0)] private float recoveryDelay=1; private float value,lastUse;
  public float Value=>value; public float Normalized=>maximum<=0?0:value/maximum; public bool CanSprint=>value>1; public event Action<float> Changed;
  private void Awake(){value=maximum;}
  private void Update(){float old=value;if(Time.time-lastUse>=recoveryDelay)value=Mathf.Min(maximum,value+recoveryPerSecond*Time.deltaTime);if(!Mathf.Approximately(old,value))Changed?.Invoke(value);}
  public bool TryConsume(float amount){if(amount<=0||value<amount)return false;value-=amount;lastUse=Time.time;Changed?.Invoke(value);return true;}
  public void RestoreFull(){value=maximum;Changed?.Invoke(value);}
 }
}