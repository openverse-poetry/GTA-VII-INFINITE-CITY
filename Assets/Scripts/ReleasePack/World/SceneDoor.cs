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
    public sealed class SceneDoor : MonoBehaviour { [SerializeField] Transform destination; [SerializeField] string requiredTag="Player"; [SerializeField] bool preserveVelocity; void OnTriggerEnter(Collider c){if(!destination||!c.CompareTag(requiredTag))return;var rb=c.attachedRigidbody;Vector3 velocity=rb?rb.velocity:Vector3.zero;c.transform.SetPositionAndRotation(destination.position,destination.rotation);if(rb&&!preserveVelocity)rb.velocity=Vector3.zero;} }
}
