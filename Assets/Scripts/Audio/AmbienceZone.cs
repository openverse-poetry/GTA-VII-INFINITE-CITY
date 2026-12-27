using UnityEngine;
namespace InfiniteCity.Audio {
 [RequireComponent(typeof(Collider))] public sealed class AmbienceZone:MonoBehaviour {
  [SerializeField] private AudioSource ambience; [SerializeField,Range(0,1)] private float targetVolume=.5f; [SerializeField,Min(0)] private float fadeSpeed=1;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void Update(){if(ambience==null)return;ambience.volume=Mathf.MoveTowards(ambience.volume,targetVolume,fadeSpeed*Time.deltaTime);}
  private void OnTriggerEnter(Collider other){if(other.CompareTag("Player")&&ambience!=null&&!ambience.isPlaying)ambience.Play();}
  private void OnTriggerExit(Collider other){if(other.CompareTag("Player"))targetVolume=0;}
 }
}