using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class DistanceActivator : MonoBehaviour { [SerializeField] Transform observer; [SerializeField] GameObject[] targets; [SerializeField] float range=100f; void Update(){if(!observer)return;bool active=(observer.position-transform.position).sqrMagnitude<=range*range;foreach(var t in targets)if(t&&t.activeSelf!=active)t.SetActive(active);} }
}
