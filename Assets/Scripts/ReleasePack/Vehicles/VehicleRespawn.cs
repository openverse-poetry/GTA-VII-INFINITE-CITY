using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleRespawn : MonoBehaviour { [SerializeField] Transform spawn; [SerializeField] Rigidbody body; public void ResetVehicle(){if(!spawn)return;transform.SetPositionAndRotation(spawn.position,spawn.rotation);if(!body)body=GetComponent<Rigidbody>();if(body){body.velocity=Vector3.zero;body.angularVelocity=Vector3.zero;}} } }
