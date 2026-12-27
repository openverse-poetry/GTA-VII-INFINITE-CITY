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
    public sealed class MovingPlatform : MonoBehaviour { [SerializeField] Transform pointA,pointB; [SerializeField,Min(.1f)] float speed=2f; bool forward=true; void Update(){if(!pointA||!pointB)return;Transform target=forward?pointB:pointA;transform.position=Vector3.MoveTowards(transform.position,target.position,speed*Time.deltaTime);if(Vector3.Distance(transform.position,target.position)<.05f)forward=!forward;} }
}
