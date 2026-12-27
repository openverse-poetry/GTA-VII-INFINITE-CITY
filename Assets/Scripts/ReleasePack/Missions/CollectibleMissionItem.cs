using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { [RequireComponent(typeof(Collider))]
public sealed class CollectibleMissionItem : MonoBehaviour { [SerializeField] ObjectiveCounter objective; void Reset(){GetComponent<Collider>().isTrigger=true;} void OnTriggerEnter(Collider c){if(!c.CompareTag("Player"))return;if(objective)objective.Add();Destroy(gameObject);} } }
