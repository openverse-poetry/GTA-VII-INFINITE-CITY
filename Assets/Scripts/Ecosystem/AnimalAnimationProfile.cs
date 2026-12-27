using UnityEngine;
namespace InfiniteCity.Ecosystem {
public enum AnimalLocomotion { Idle, Walk, Trot, Run, Sprint, Swim, Fly, Climb, Burrow }
[CreateAssetMenu(menuName="Infinite City/Ecosystem/Animal Animation Profile")]
public sealed class AnimalAnimationProfile:ScriptableObject {
 [Header("Animator contract")]
 public string locomotionFloat="Locomotion";
 public string speedFloat="Speed";
 public string alertFloat="Alert";
 public string actionTrigger="Action";
 [Header("Supported movement")]
 public bool walk=true,trot=true,run=true,sprint=true,swim,fly,climb,burrow;
 [Header("Variation ranges")]
 [Range(0,1)] public float idleVariation=.35f;
 [Range(0,1)] public float gaitVariation=.2f;
 [Range(0,1)] public float turnVariation=.25f;
 [Min(0)] public float minimumActionInterval=2,maximumActionInterval=8;
 public AnimationClip[] authoredClips;
 public bool Supports(AnimalLocomotion mode) {
  switch(mode){case AnimalLocomotion.Walk:return walk;case AnimalLocomotion.Trot:return trot;case AnimalLocomotion.Run:return run;case AnimalLocomotion.Sprint:return sprint;case AnimalLocomotion.Swim:return swim;case AnimalLocomotion.Fly:return fly;case AnimalLocomotion.Climb:return climb;case AnimalLocomotion.Burrow:return burrow;default:return true;}
 }
}
}