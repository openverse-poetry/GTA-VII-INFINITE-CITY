using System; using UnityEngine;
namespace InfiniteCity.Missions {
 [Serializable] public sealed class MissionObjective {
  [SerializeField] private string id; [SerializeField] private string description; [SerializeField,Min(1)] private int required=1; [SerializeField] private int progress;
  public string Id=>id; public string Description=>description; public int Progress=>progress; public int Required=>required; public bool IsComplete=>progress>=required; public event Action<MissionObjective> Completed;
  public void AddProgress(int amount=1){if(amount<=0||IsComplete)return;progress=Mathf.Min(required,progress+amount);if(IsComplete)Completed?.Invoke(this);}
  public void Reset(){progress=0;}
 }
}