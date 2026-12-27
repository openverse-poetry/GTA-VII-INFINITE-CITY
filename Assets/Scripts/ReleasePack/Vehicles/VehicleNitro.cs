using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleNitro : MonoBehaviour { [SerializeField] Rigidbody body; [SerializeField] float force=1200,capacity=3; public float Charge{get;private set;} void Awake(){Charge=capacity;} void FixedUpdate(){if(body&&Charge>0&&Input.GetKey(KeyCode.LeftControl)){body.AddForce(transform.forward*force);Charge=Mathf.Max(0,Charge-Time.fixedDeltaTime);}} public void Refill(){Charge=capacity;} } }
