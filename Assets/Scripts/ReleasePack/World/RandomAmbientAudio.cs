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
    public sealed class RandomAmbientAudio : MonoBehaviour { [SerializeField] AudioSource source; [SerializeField] AudioClip[] clips; [SerializeField] Vector2 interval=new Vector2(8,20); float next; void Update(){if(!source||clips==null||clips.Length==0||Time.time<next)return;source.PlayOneShot(clips[Random.Range(0,clips.Length)]);next=Time.time+Random.Range(interval.x,interval.y);} }
}
