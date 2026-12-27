using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleHandbrake : MonoBehaviour { [SerializeField] WheelCollider[] wheels; public void SetEngaged(bool value){foreach(var w in wheels)if(w)w.brakeTorque=value?5000:0;} } }
