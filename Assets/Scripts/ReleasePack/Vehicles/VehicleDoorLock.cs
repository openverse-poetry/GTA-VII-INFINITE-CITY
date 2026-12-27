using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleDoorLock : MonoBehaviour { public bool Locked{get;private set;}=true; public void Toggle(){Locked=!Locked;} public bool CanEnter()=>!Locked; } }
