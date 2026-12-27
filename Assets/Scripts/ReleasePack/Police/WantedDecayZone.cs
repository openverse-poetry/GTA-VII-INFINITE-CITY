using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WantedDecayZone : MonoBehaviour { [SerializeField] InfiniteCity.Police.WantedDirector director; [SerializeField] float decayPerSecond=.2f; void OnTriggerStay(Collider c){if(c.CompareTag("Player")&&director)director.ReduceHeat(decayPerSecond*Time.deltaTime);} } }
