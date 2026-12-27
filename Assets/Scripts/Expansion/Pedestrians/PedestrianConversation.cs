// PedestrianConversation: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianConversation : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float moveSpeed = 4;
        [SerializeField] private float turnSpeed = 160f;
        private void Update(){ if(target==null)return; Vector3 d=target.position-transform.position; d.y=0f; if(d.sqrMagnitude<0.01f)return; transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),turnSpeed*Time.deltaTime); transform.position=Vector3.MoveTowards(transform.position,target.position,moveSpeed*Time.deltaTime); }
    }
}
