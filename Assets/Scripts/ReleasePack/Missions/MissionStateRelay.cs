using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class MissionStateRelay : MonoBehaviour { [SerializeField] GTA7.Missions.MissionRuntime mission; [SerializeField] UnityEngine.Events.UnityEvent onComplete,onFail; void OnEnable(){if(mission)mission.StateChanged+=Changed;} void OnDisable(){if(mission)mission.StateChanged-=Changed;} void Changed(GTA7.Missions.MissionState s){if(s==GTA7.Missions.MissionState.Completed)onComplete?.Invoke();if(s==GTA7.Missions.MissionState.Failed)onFail?.Invoke();} } }
