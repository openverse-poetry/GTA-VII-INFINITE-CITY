using UnityEngine;
namespace InfiniteCity.Player {
 [RequireComponent(typeof(CharacterController))] public sealed class PlayerFootstepAudio:MonoBehaviour {
  [SerializeField] private AudioSource source; [SerializeField] private AudioClip[] clips; [SerializeField,Min(.1f)] private float stepDistance=1.8f; private CharacterController controller; private Vector3 previous; private float travelled;
  private void Awake(){controller=GetComponent<CharacterController>();previous=transform.position;}
  private void Update(){float moved=Vector3.Distance(transform.position,previous);previous=transform.position;if(!controller.isGrounded||moved<.001f)return;travelled+=moved;if(travelled<stepDistance)return;travelled=0;if(source==null||clips==null||clips.Length==0)return;source.PlayOneShot(clips[Random.Range(0,clips.Length)]);}
 }
}