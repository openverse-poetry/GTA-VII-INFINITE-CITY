using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ItemGate : MonoBehaviour { [SerializeField] CollectibleCounter counter; [SerializeField] int required=3; [SerializeField] GameObject barrier; void Update(){if(barrier&&counter)barrier.SetActive(counter.Count<required);} } }
