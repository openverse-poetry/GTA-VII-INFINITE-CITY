using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerVelocityReader : MonoBehaviour { [SerializeField] Rigidbody body; public Vector3 Velocity=>body?body.velocity:Vector3.zero; public float Speed=>Velocity.magnitude; void Awake(){if(!body)body=GetComponent<Rigidbody>();} } }
