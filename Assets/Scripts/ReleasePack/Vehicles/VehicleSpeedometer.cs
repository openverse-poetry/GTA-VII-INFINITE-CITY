using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleSpeedometer : MonoBehaviour { [SerializeField] Rigidbody body; [SerializeField] TMPro.TMP_Text label; void Update(){if(body&&label)label.text=Mathf.RoundToInt(body.velocity.magnitude*3.6f)+" km/h";} } }
