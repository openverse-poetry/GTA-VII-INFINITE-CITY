using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class CheckpointMissionObjective : MonoBehaviour { [SerializeField] ObjectiveCounter objective; public void MarkReached(){if(objective)objective.Add();} } }
