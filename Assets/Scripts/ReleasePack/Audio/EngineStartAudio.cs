using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class EngineStartAudio : MonoBehaviour { [SerializeField] AudioSource source; [SerializeField] AudioClip startClip; public void PlayStart(){if(source&&startClip)source.PlayOneShot(startClip);} } }
