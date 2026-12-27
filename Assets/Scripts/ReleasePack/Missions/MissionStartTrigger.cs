using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { [RequireComponent(typeof(Collider))]
public sealed class MissionStartTrigger : MonoBehaviour { [SerializeField] GTA7.Missions.MissionRuntime mission; void Reset(){GetComponent<Collider>().isTrigger=true;} void OnTriggerEnter(Collider c){if(c.CompareTag("Player")&&mission)mission.StartMission();} } }
