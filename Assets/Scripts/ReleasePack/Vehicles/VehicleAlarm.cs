using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleAlarm : MonoBehaviour { [SerializeField] AudioSource siren; public void Trigger(){if(siren&&!siren.isPlaying)siren.Play();} public void Stop(){if(siren)siren.Stop();} } }
