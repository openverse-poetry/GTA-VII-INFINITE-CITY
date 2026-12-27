using System; using UnityEngine;
namespace InfiniteCity.Missions {
 [CreateAssetMenu(menuName="Infinite City/Mission Definition")] public sealed class MissionDefinition:ScriptableObject {
  [SerializeField] private string missionId; [SerializeField] private string title; [TextArea(2,5)][SerializeField] private string briefing; [SerializeField,Min(0)] private int reward; [SerializeField] private MissionStep[] steps;
  public string Id=>missionId; public string Title=>title; public string Briefing=>briefing; public int Reward=>reward; public MissionStep[] Steps=>steps;
  private void OnValidate(){if(string.IsNullOrWhiteSpace(missionId))missionId=name.ToLowerInvariant().Replace(" ","-");if(reward<0)reward=0;}
 }
 [Serializable] public sealed class MissionStep { public string objectiveId; [TextArea] public string description; [Min(1)] public int target=1; }
}