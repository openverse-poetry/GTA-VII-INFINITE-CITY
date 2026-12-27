using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleDamageSmokeEmitter : MonoBehaviour { [SerializeField] ParticleSystem smoke; public void SetLevel(float level){if(!smoke)return;if(level>.6f&&!smoke.isPlaying)smoke.Play();if(level<=.6f&&smoke.isPlaying)smoke.Stop();} } }
