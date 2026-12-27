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
    public sealed class ProximityAudio : MonoBehaviour { [SerializeField] Transform listener; [SerializeField] AudioSource source; [SerializeField] float maxDistance=25f; void Update(){if(!listener||!source)return;float d=Vector3.Distance(listener.position,transform.position);source.volume=Mathf.Clamp01(1f-d/maxDistance);} }
}
