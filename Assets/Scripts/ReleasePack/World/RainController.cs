using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class RainController : MonoBehaviour { [SerializeField] ParticleSystem rain; [SerializeField] AudioSource ambience; public void SetRain(bool value){if(rain){if(value&&!rain.isPlaying)rain.Play();if(!value)rain.Stop();}if(ambience){if(value&&!ambience.isPlaying)ambience.Play();if(!value)ambience.Stop();}} } }
