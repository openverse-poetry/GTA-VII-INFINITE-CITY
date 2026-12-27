using UnityEngine;
using UnityEngine.AI;
namespace InfiniteCity.Ecosystem {
[RequireComponent(typeof(Animator))]
public sealed class AnimalAnimationDriver:MonoBehaviour {
 [SerializeField] AnimalAnimationProfile profile;
 [SerializeField] NavMeshAgent agent;
 [SerializeField] Animator animator;
 [SerializeField] float speedDamp=0.15f;
 int locomotionHash,speedHash,alertHash,actionHash;
 void Awake(){
  if(!animator)animator=GetComponent<Animator>();
  if(!agent)agent=GetComponentInParent<NavMeshAgent>();
  if(profile){locomotionHash=Animator.StringToHash(profile.locomotionFloat);speedHash=Animator.StringToHash(profile.speedFloat);alertHash=Animator.StringToHash(profile.alertFloat);actionHash=Animator.StringToHash(profile.actionTrigger);}
 }
 void Update(){
  if(!profile||!animator)return;
  float speed=agent&&agent.enabled?agent.velocity.magnitude:0f;
  animator.SetFloat(speedHash,speed,speedDamp,Time.deltaTime);
  animator.SetFloat(locomotionHash,speed<.08f?0f:Mathf.Clamp01(speed/Mathf.Max(.1f,agent?agent.speed:1f)));
 }
 public void SetAlert(float normalized){if(profile&&animator)animator.SetFloat(alertHash,Mathf.Clamp01(normalized));}
 public void PlayAction(){if(profile&&animator&&!string.IsNullOrEmpty(profile.actionTrigger))animator.SetTrigger(actionHash);}
 public void SetLocomotionSpeed(float value){if(profile&&animator)animator.SetFloat(speedHash,Mathf.Max(0,value));}
}
}