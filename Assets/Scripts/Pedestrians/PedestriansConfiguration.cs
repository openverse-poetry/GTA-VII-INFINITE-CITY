using System;
using UnityEngine;

namespace InfiniteCity.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestriansConfiguration : MonoBehaviour
    {
        [SerializeField] private Transform target;
                [SerializeField, Min(0f)] private float speed = 7f;
                [SerializeField, Min(0f)] private float turnSpeed = 270f;
                public void SetTarget(Transform next){ target = next; }
                private void Update(){ if(target == null) return; Vector3 delta = target.position - transform.position; delta.y = 0f; if(delta.sqrMagnitude < 0.0001f) return; Quaternion desired = Quaternion.LookRotation(delta.normalized); transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * Time.deltaTime); transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime); }
    }
}
