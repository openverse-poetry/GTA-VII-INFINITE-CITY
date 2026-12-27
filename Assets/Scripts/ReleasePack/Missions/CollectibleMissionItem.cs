using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class CollectibleMissionItem : MonoBehaviour { [RequireComponent(typeof(Collider))] [SerializeField] ObjectiveCounter objective; void Reset(){GetComponent<Collider>().isTrigger=true;} void OnTriggerEnter(Collider c){if(!c.CompareTag("Player"))return;if(objective)objective.Add();Destroy(gameObject);} } }
