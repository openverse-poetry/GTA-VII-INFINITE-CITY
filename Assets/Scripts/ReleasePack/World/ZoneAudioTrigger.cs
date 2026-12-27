using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ZoneAudioTrigger : MonoBehaviour { [SerializeField] AudioSource source; [SerializeField] AudioClip clip; void OnTriggerEnter(Collider c){if(c.CompareTag("Player")&&source&&clip){source.clip=clip;source.Play();}} void OnTriggerExit(Collider c){if(c.CompareTag("Player")&&source)source.Stop();} } }
