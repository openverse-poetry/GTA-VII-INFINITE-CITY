using System;
using UnityEngine;

namespace InfiniteCity.Multiplayer
{
    [DisallowMultipleComponent]
    public sealed class MultiplayerPresenter : MonoBehaviour
    {
        [SerializeField] private Transform target;
                [SerializeField, Min(0f)] private float speed = 3f;
                [SerializeField, Min(0f)] private float turnSpeed = 150f;
                public void SetTarget(Transform next){ target = next; }
                private void Update(){ if(target == null) return; Vector3 delta = target.position - transform.position; delta.y = 0f; if(delta.sqrMagnitude < 0.0001f) return; Quaternion desired = Quaternion.LookRotation(delta.normalized); transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * Time.deltaTime); transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime); }
    }
}
