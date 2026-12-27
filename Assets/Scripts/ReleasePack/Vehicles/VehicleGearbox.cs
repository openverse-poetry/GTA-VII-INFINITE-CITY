using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleGearbox : MonoBehaviour { [SerializeField] int gears=5; public int Gear{get;private set;}=1; public void ShiftUp(){Gear=Mathf.Min(gears,Gear+1);} public void ShiftDown(){Gear=Mathf.Max(1,Gear-1);} } }
