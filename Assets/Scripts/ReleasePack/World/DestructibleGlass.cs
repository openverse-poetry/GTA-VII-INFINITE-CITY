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
    public sealed class DestructibleGlass : MonoBehaviour { [SerializeField] Renderer glass; [SerializeField] GameObject shards; [SerializeField] AudioSource audioSource; bool broken; public void Break(){if(broken)return;broken=true;if(glass)glass.enabled=false;if(shards)shards.SetActive(true);if(audioSource)audioSource.Play();} }
}
