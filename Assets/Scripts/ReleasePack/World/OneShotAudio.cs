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
    public sealed class OneShotAudio : MonoBehaviour { [SerializeField] AudioSource source; [SerializeField] AudioClip clip; [SerializeField,Range(0,1)] float volume=1; public void Play(){if(source&&clip)source.PlayOneShot(clip,volume);} }
}
