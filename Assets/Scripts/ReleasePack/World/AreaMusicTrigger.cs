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
    [RequireComponent(typeof(Collider))] public sealed class AreaMusicTrigger : MonoBehaviour { [SerializeField] AudioSource source; [SerializeField] AudioClip clip; [SerializeField,Range(0,1)] float volume=.6f; void Reset(){GetComponent<Collider>().isTrigger=true;} void OnTriggerEnter(Collider c){if(c.CompareTag("Player")&&source&&clip){source.clip=clip;source.volume=volume;source.loop=true;source.Play();}} }
}
