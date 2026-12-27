using UnityEngine;
namespace InfiniteCity.Ecosystem {
[CreateAssetMenu(menuName="Infinite City/Ecosystem/Population Budget")]
public sealed class WildlifePopulationBudget:ScriptableObject {
 [Min(0)] public int activeAgentLimit=48;
 [Min(0)] public int nearPlayerLimit=16;
 [Min(1)] public float fullSimulationRadius=120;
 [Min(1)] public float simplifiedSimulationRadius=600;
 [Min(1)] public float updateInterval=1;
 [Range(0,1)] public float distantPopulationRepresentation=.15f;
 public bool useSeasonalDensity=true;
 public bool useTimeOfDayActivity=true;
}
}