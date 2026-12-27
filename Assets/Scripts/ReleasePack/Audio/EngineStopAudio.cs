using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class EngineStopAudio : MonoBehaviour { [SerializeField] AudioSource source; public void StopEngine(){if(source)source.Stop();} } }
