using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class AnimatorParameter : MonoBehaviour { [SerializeField] Animator animator; [SerializeField] string parameter="Speed"; public void SetFloat(float value){if(animator)animator.SetFloat(parameter,value);} public void SetBool(bool value){if(animator)animator.SetBool(parameter,value);} public void SetTrigger(){if(animator)animator.SetTrigger(parameter);} }
}
