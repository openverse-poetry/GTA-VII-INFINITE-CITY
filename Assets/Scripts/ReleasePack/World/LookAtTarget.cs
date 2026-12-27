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
    public sealed class LookAtTarget : MonoBehaviour { [SerializeField] Transform target; [SerializeField] float speed=5f; void LateUpdate(){if(!target)return;Vector3 d=target.position-transform.position;if(d.sqrMagnitude>.001f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),speed*Time.deltaTime);} }
}
